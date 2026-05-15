# CYSA Console — Beta Test Feedback Report

**Tester:** Willie
**Build tested:** CYSA v2.0 (Console)
**Test script:** CYSA Console Beta Test Script (sections 1–10)

\---

## TL;DR

The bot works well for **single-topic, clearly worded questions** (e.g. "how do I create a strong password", "is public wifi safe"), and the **sentiment/tone openers** ("That sounds stressful…", "That can be confusing…", "Start with these steps now…") generally fire correctly when the matching phrases are present. The fallback for unrelated input also behaves and doesn't crash.

The main weak areas are:

1. **Name capture is fully broken** — "my name is X" never gets recognised.
2. **`help` command doesn't show the help content** that's defined in the config.
3. **Composite (multi-topic) responses are unreliable** — high-risk multi-disclosure inputs often return only one topic.
4. **The "yes / immediate steps" flow repeats the same content** instead of giving distinct action steps.
5. **`virus` matches the attachments topic** instead of the antivirus/malware topic.
6. **`scam messages` topic almost never fires** — phishing emails wins instead.

Details, suspected causes, and config references are below.

\---

## ✅ What worked well

|Test|Input|Result|
|-|-|-|
|§4|`How do i create a strong password?`|Correct topic, three relevant password sub-topics returned|
|§4|`I received a suspicious email with link`|Correct topic + consent offer|
|§4|`I shared my OTP code`|Correct topic, urgency implied, consent offer|
|§4|`is public wifi safe?`|Correct topic + related "secure websites" sub-topic|
|§6|`I am worried that I clicked a suspicious link`|Worried opener ("That sounds stressful…") + correct topic|
|§6|`I am confused about whether this email is real`|Confused opener fired correctly|
|§6|`I am frustrated because I keep getting scam messages`|Frustrated opener fired correctly|
|§6|`urgent help me now, I shared my password and OTP`|Urgent opener ("Start with these steps now:") fired correctly|
|§7|`no thank you` after a topic offer|Acknowledged properly|
|§8|`what is the best pizza topping?`|Fallback, no crash|
|§7|`yes` after a topic offer|Continued the topic, didn't reset context|

The tone-of-voice system is the strongest part of the build — when it triggers, it adds real warmth and feels like a chatbot that "gets" the user.

\---

## 🔴 Critical issues

### 1\. Name memory is completely broken

**Test section:** §3 (Name Memory)

**Inputs that all failed:**

```
Hi CYSA, im Willie       → smalltalk\_greeting (greeting only)
I am Willie              → "I'm not sure I understand."
My name is Willie        → "Could you rephrase that?"
my name is Willie        → "Could you rephrase that?"
my name is Alex          → "Could you rephrase that?"
```

**Expected:** Name acknowledged, optionally used in later responses (the `openingGreeting` template even has a `\[username]` placeholder).

**Suspected cause:**
The regex in `memoryExtractionPatterns` looks correct:

```
"pattern": "\\\\b(?:my name is|call me|you can call me)\\\\s+(\[A-Za-z]\[A-Za-z'-]{1,30})\\\\b"
```

That pattern *should* match `my name is Alex`. The likely problem is one of:

* The extractor runs but there's **no response template that fires on name capture**, so the input drops through to the fallback.
* The extractor isn't actually being invoked before scoring.
* Even when captured, `\[username]` is never substituted because `openingGreeting` only runs once at startup (and that startup line also didn't appear in the transcript — see issue #7).

**Also:** the `openingGreeting` defined in `systemMessages` (`Hello \[username]! I'm CYSA…`) never appears at app start in the transcript. The startup block only printed `Chatbot.Console` / `Type /exit to quit.`. So the entire `systemMessages` block may not be wired up at all.

\---

### 2\. `help` command does nothing useful

**Test section:** §2

**Input:** `help`
**Got:** The `smalltalk\_greeting` response (same as `hi`).
**Expected:** A response built from `helpHeader` + `helpItems` in `systemMessages`.

The config has this:

```json
"helpHeader": "I can help with:",
"helpItems": \[
  "Greeting you and introducing myself",
  "Explaining my purpose",
  "Password safety advice",
  "Phishing scam awareness",
  "Safe browsing tips"
]
```

…but `help` isn't routed to it. The keyword `help` is only listed in `affirmativePhrases` (as a synonym for "yes"), which probably explains why typing `help` after a topic offer would behave like consent, but on its own it has no dedicated handler.

**Fix idea:** add a `help` keyword (or command) that returns a response built from `helpHeader` + `helpItems`.

\---

### 3\. Composite responses don't fire when they should

**Test section:** §5

This is the most concerning bug because the test script's expected outcomes explicitly require compiled responses for high-risk situations.

|Input|Expected|Got|
|-|-|-|
|`I clicked a suspicious link, entered my password, and shared my OTP code`|Links + password + OTP (3 topics, urgent tone)|**Only `otp\_codes`**|
|`Someone sent me an attachment and a download link, and I think I have a virus`|Attachments + download link + virus/malware|**Only `phishing\_attachments`**|
|`urgent help me now, I shared my password and OTP`|Password + OTP (urgent tone)|Urgent tone ✓, but **3 password sub-topics and zero OTP content**|
|`I got a scam message with a banking link and now I am worried`|Scam + banking + suspicious link (worried tone)|Worried tone ✓, but **only `phishing\_email\_link`**|

**Suspected cause:**
`compositeResponse` is enabled:

```json
"enabled": true,
"maximumResponses": 3,
"minimumScore": 4,
"secondaryResponseMinimumScore": 3,
"secondaryWithinTopScore": 3
```

But the secondaries are clearly being filtered out. Possible reasons:

* `secondaryWithinTopScore: 3` means a secondary topic must score within 3 points of the top topic. For "link + password + OTP", the OTP-related keywords (`otp`, `one time password`, `shared`, `code`) probably score very high (multiple weight-5 matches), while `password` and `link` end up more than 3 points behind and get dropped.
* The `password` family (strong / reuse / reset / manager) all share keywords, so a single "password" mention may inflate one sub-topic's score and push the others over the within-top-score gap — visible in the **urgent password+OTP test** where the bot returned three password sub-topics but no OTP at all.
* The scoring may also be giving extra weight to the *most recently mentioned* topic rather than the most dangerous one.

**Fix ideas:**

* Loosen `secondaryWithinTopScore` to 5–6, or change the logic so that any topic with score ≥ `minimumScore` is included up to `maximumResponses`, regardless of distance from the top.
* When multiple `memoryExtractionPatterns` fire in the same input (`ClickedSuspiciousLink` + `EnteredPassword` + `SharedCode`), force-include all of their corresponding topics in the composite — these patterns already exist precisely to flag high-risk disclosures.

\---

### 4\. "Immediate steps" duplicates the topic body

**Test section:** §4 (multiple)

Example (OTP):

```
bot > For one-time codes,
      - never share one-time passwords or verification codes with anyone…
      - treat unexpected codes as a warning…
      - change your password and review account security…
      Would you like immediate steps for one-time codes?

you > yes
bot > Sure. Here are the steps:
      - never share one-time passwords or verification codes with anyone…
      - treat unexpected codes as a warning…
      - change your password and review account security…
```

The "yes" response is **the same three bullets** as the overview. The consent flow becomes pointless because the user gets the same information either way.

**Suspected cause:**
The response objects in `responses.json` only have a `body` field — there's no separate `actionSteps` field. So `ConsentAccepted` just re-prints `body`.

**Fix idea:**
Add a second field to each response (e.g. `immediateSteps`) with concrete, numbered next-action items distinct from the overview. For OTP this should be things like: *"1. Change your password right now from a clean device. 2. Sign out of all other sessions. 3. Enable MFA via authenticator app, not SMS. 4. Check the account's login history."*

This is also a content gap — even the overview bullets are pretty generic. The test script's expected behaviour for `I clicked a suspicious link, what should I do now?` is "clear step-by-step safety guidance", and the current data doesn't really contain that.

\---

### 5\. `I think I have a virus` → attachments topic (wrong topic)

**Test section:** §4

**Input:** `I think I have a virus`
**Got:** `phishing\_attachments` ("I can help with unexpected attachments…")
**Expected:** `antivirus\_malware`.

**Suspected cause:**
`i think i have a virus` is listed verbatim in `problemDisclosurePhrases`. If disclosure-phrase routing maps that phrase to a topic, the mapping is wrong — it's going to attachments instead of malware. Alternatively, no mapping exists and the scorer is picking attachments by mistake (there's no obvious reason it would; `virus` weighs 3 to `antivirus\_malware` and nothing in the input matches `attachment` keywords).

A quick way to verify: log the candidate score list for that input and see what's beating `antivirus\_malware`. My bet is on a hardcoded disclosure-phrase → response map.

The same wrong routing then happens again in §5: `Someone sent me an attachment and a download link, and I think I have a virus` returns only the attachments topic and never mentions malware. Two symptoms, same root cause.

\---

## 🟠 Major issues

### 6\. `scam message` topic loses to `phishing\_email\_link`

**Test sections:** §6, §7

**Inputs:**

* `I am frustrated because I keep getting scam messages` → phishing\_email\_link topic
* `I got a scam message` → phishing\_email\_link topic
* `I got a scam message with a banking link and now I am worried` → phishing\_email\_link topic (no banking)

**Expected:** `scam\_messages` topic (or at least *included* in a composite).

**Suspected cause:**
In `keywords.json`:

* `scam` → `phishing\_email\_link` (weight 3) **and** `scam\_messages` (weight 3)
* `message` → `scam\_messages` (weight 3)

Even though `scam\_messages` should be tied or ahead, it's losing every time. Possibilities:

* Tie-breaking falls back to `priority`, and `phishing\_email\_link` has priority 10 (lower number wins?) vs `scam\_messages` at 130. If lower-number = higher priority, `phishing\_email\_link` will *always* beat `scam\_messages` in a tie.
* The `scam` keyword's weight-3 link to `phishing\_email\_link` shouldn't even exist — it should arguably link only to `scam\_messages`. Right now `scam` is double-counted in favour of phishing.

**Fix idea:** remove the `scam → phishing\_email\_link` link, or weight it lower than `scam → scam\_messages`. Also re-check the priority tiebreaker direction.

\---

### 7\. Startup greeting + ASCII art not displayed

**Test section:** §1

The bot config has:

```json
"startUpDisplay": { "enabled": true, "asciiArt": \[...] }
"openingGreeting": "Hello \[username]! I'm CYSA - your Cyber Safety Assistant..."
```

The transcript shows none of this — just `Chatbot.Console` / `Type /exit to quit.`. Either:

* This block is for a future GUI build (`uiText` block has `"inputPromptLabel": "You:"`, but the console uses `you >`), or
* The console build isn't reading these fields.

**Fix idea:** confirm which build consumes which config. If the console *should* show the ASCII banner, hook it up.

\---

### 8\. Help-request signal doesn't bypass the consent offer

**Test section:** §4

**Input:** `I clicked a suspicious link, what should I do now?`
**Got:** `I can help with suspicious emails and links. Would you like immediate steps for suspicious emails and links?`
**Expected:** Clear step-by-step safety guidance straight away.

The user has:

* Disclosed a problem (`i clicked a suspicious link` is in `problemDisclosurePhrases`), and
* Explicitly asked for help (`what should i do now` is in `helpRequestPhrases`).

When both fire, the consent offer is redundant and slightly insulting — the user is literally asking "what do I do?" and the bot replies "would you like me to tell you?".

**Fix idea:** when disclosure + help-request co-occur, skip `ProblemAcknowledged` and go directly to `ActionSteps` (or `FollowUpActionSteps`).

\---

## 🟡 Minor issues

### 9\. `calmly` doesn't trigger the Calm tone

**Test section:** §6
**Input:** `I calmly want to learn about password managers`
**Got:** Correct topic (password\_manager), but no Calm opener.

`Calm` phrases in `sentimentTone.json` are: `"just curious", "wondering", "can you explain", "i want to learn", "for future reference"`. Actually `i want to learn` should match this input — so the bug is either that the phrase-matching is too strict (case, whitespace, or whole-phrase only), or `weight: 2` is below `minimumScore: 3` and Calm never crosses the threshold on a single phrase hit.

If `minimumScore` is genuinely 3 and Calm's `weight` is 2, **Calm can never fire on a single phrase** — you'd need two Calm phrases in one input to clear the bar. Worth checking.

### 10\. Short single-character input → fallback

**Input:** `H`
**Got:** `"I'm not sure I understand."`

Probably fine — but if you want, a "did you mean to say hello?" hint after a single-letter input would be friendlier.

### 11\. Test script section §9 (empty input) wasn't reachable in my session

I didn't test pressing Enter on a blank line. Worth covering in your next pass — it's a common crash vector.

### 12\. Greeting + name in one sentence isn't decomposed

**Input:** `Hi CYSA, im Willie`
**Got:** `smalltalk\_greeting` only — name not captured even though `im Willie` is essentially "I am Willie".

The regex doesn't include `i'm` / `im` as variants. Worth adding:

```
\\b(?:my name is|call me|you can call me|i am|i'm|im)\\s+(\[A-Za-z]\[A-Za-z'-]{1,30})\\b
```

(Though `i am` is risky — it'll match "I am worried"; you'd need to exclude common sentiment words. Safer to stick with `my name is` / `call me` / `i'm <Name>` only when the captured word isn't a sentiment phrase.)

### 13\. Single-topic queries sometimes give *too much*

`How do i create a strong password?` returned **three full password sub-topics** (strong / reuse / reset). That's a lot of bullets for one question. The composite logic feels inverted: it over-triggers on simple queries and under-triggers on dangerous ones (issue #3).

\---

## Suggested fix priority order

If your friend wants a single ordered list, I'd attack these in this sequence:

1. **#3 Composite responses** — biggest safety impact. The bot is supposed to compile multi-risk situations, and right now a user who's just been phished, password-leaked, *and* OTP-leaked gets advice on only one of the three. Worst-case it leaves them less safe than they should be.
2. **#5 `virus` → attachments mismatch** — clear wrong-topic bug, probably a one-line config or routing fix.
3. **#4 Consent flow duplication** — add `immediateSteps` field to responses and populate it. Touches data, not logic.
4. **#1 Name memory** — wire up the extracted name to a response template and to `\[username]` substitution.
5. **#2 `help` command** — small change, big UX win.
6. **#6 Scam vs phishing tiebreak** — fix keyword weights and check priority direction.
7. **#8 Skip consent when help is explicitly requested** — small logic change.
8. **#7 Startup banner**, **#9 Calm threshold**, **#10–13** — polish.

\---

## Closing note

This is genuinely a solid foundation — the intent/topic system, tone openers, and consent flow are all well thought out. Most of what's broken is **wiring** (config fields that aren't being read) and **scoring tuning** (composite threshold), not architecture. Once the composite logic is reliable and the consent flow gives genuinely new content on "yes", this is going to feel like a proper assistant rather than a keyword matcher.

Happy to do a second pass after fixes land.
