"use strict";
const {tracks, cards} = CertObjectives;
const get = id => document.getElementById(id);
const track = get("track");
const habitats = {editor:"C# scene and asset generator",logic:"C# gameplay and state lab",xr:"C# XR interaction room",
  industry:"C# industry configurator",release:"Build and evidence tools"};
const storageKey = "unity-certification-lab-v1";
let history = Object.create(null);
let index = 0;
try {
  const loaded = JSON.parse(localStorage.getItem(storageKey));
  if (loaded && typeof loaded === "object") for (const card of cards) if (loaded[card.id] === true) history[card.id] = true;
} catch { /* The trainer still works if file storage is unavailable. */ }
function element(tag, value) {
  const node = document.createElement(tag);
  node.textContent = value;
  return node;
}
for (const [id, name] of tracks) {
  const option = element("option", name);
  option.value = id;
  track.append(option);
}
const activeCards = () => cards.filter(card => card.tracks.includes(track.value));
function updateProgress() {
  const active = activeCards();
  get("progress").textContent = active.filter(card => history[card.id]).length + " / " + active.length + " scenarios answered correctly";
}
function render() {
  const active = activeCards();
  const card = active[index];
  const source = element("a","Official track information");
  source.href = tracks.find(t => t[0] === track.value)[2];
  get("source").replaceChildren(source);
  updateProgress();
  const title = element("h3", card.title);
  const prompt = element("p",card.prompt);
  const choices = element("div","");
  choices.className = "options";
  const feedback = element("p",""); feedback.className = "feedback"; feedback.setAttribute("role","status");
  const order = [0,1,2].map(i => (i + index + track.selectedIndex) % 3);
  for (const i of order) {
    const button = element("button",card.answers[i]); button.type = "button";
    button.setAttribute("aria-pressed","false");
    button.onclick = () => {
      for (const choice of choices.children) choice.setAttribute("aria-pressed", String(choice === button));
      feedback.textContent = (i === card.correct ? "Correct. " : "Try again. ") + card.why;
      if (i === card.correct) {
        history[card.id] = true;
        try { localStorage.setItem(storageKey, JSON.stringify(history)); } catch { /* Session progress is still available. */ }
        updateProgress();
      }
    };
    choices.append(button);
  }
  const lab = element("p", "Companion exercise: " + habitats[card.lab]); lab.className = "lab";
  get("card").replaceChildren(title, prompt, choices, feedback, lab);
}
track.onchange = () => { index = 0; render(); };
get("next").onclick = () => { index = (index + 1) % activeCards().length; render(); get("card").querySelector("h3").setAttribute("tabindex","-1"); get("card").querySelector("h3").focus(); };
let state = {phase:"ready",score:0};
const showState = (message = "") => { get("state").textContent = state.phase + " · score " + state.score + (message ? " · " + message : ""); };
get("state-actions").addEventListener("click", ({target}) => {
  if (target.tagName !== "BUTTON") return;
  try { state = CertEngine.advance(state, target.textContent, 1); showState(); } catch(err) { showState(err.message); }
});
function showAxis() { const value = Number(get("axis").value); get("axis-result").textContent = value.toFixed(2) + " → " + CertEngine.deadzone(value).toFixed(3); }
get("axis").oninput = showAxis;
get("import").onclick = () => {
  try { const result = CertEngine.importParts(get("catalog").value); get("catalog-result").textContent = "Accepted: " + [...result.keys()].join(", "); }
  catch (err) { get("catalog-result").textContent = "Rejected: " + err.message; }
};
get("validate").onclick = () => {
  try {
    const data = JSON.parse(get("release").value);
    if (!data || typeof data !== "object" || Array.isArray(data)) throw new Error("Expected a record");
    const result = CertEngine.checkRelease(data);
    get("release-result").textContent = result.length ? "Missing: " + result.join(", ") : "Required fields present. Run the actual target smoke test.";
  } catch (err) { get("release-result").textContent = err.message; }
};
showState(); showAxis(); render();
