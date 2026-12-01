(function (root) {
  "use strict";
  const allowed = { ready:["start"], running:["score","finish"], complete:["reset"] };
  function advance(state, action, points = 0) {
    if (!allowed[state.phase]?.includes(action)) throw new Error("Invalid transition");
    if (action === "score" && (!Number.isSafeInteger(points) || points < 0 || !Number.isSafeInteger(state.score + points))) {
      throw new Error("Invalid score");
    }
    if (action === "start") return {phase:"running",score:0};
    if (action === "finish") return {...state,phase:"complete"};
    if (action === "reset") return {phase:"ready",score:0};
    return {...state,score:state.score+points};
  }
  function deadzone(value, threshold = 0.2) {
    if (!Number.isFinite(value) || !Number.isFinite(threshold) || threshold < 0 || threshold >= 1) throw new Error("Invalid input range");
    const magnitude = Math.min(1, Math.abs(value));
    return magnitude <= threshold ? 0 : Math.sign(value) * (magnitude - threshold) / (1 - threshold);
  }
  function importParts(raw) {
    const list = JSON.parse(raw);
    if (!Array.isArray(list) || list.length === 0) throw new Error("Expected a nonempty part array");
    const catalog = new Map();
    for (const entry of list) {
      if (!entry || typeof entry.id !== "string" || !entry.id.trim() || typeof entry.label !== "string" || !entry.label.trim() ||
          !Number.isFinite(entry.massKg) || entry.massKg <= 0) throw new Error("Each part requires an ID, label, and positive kg value");
      const id = entry.id.trim();
      if (catalog.has(id)) throw new Error("Duplicate part ID: " + id);
      catalog.set(id, {...entry, id});
    }
    return catalog;
  }
  function checkRelease(config) {
    const required = ["revision","target","editor","artifact","evidence"];
    return required.filter(key => typeof config[key] !== "string" || !config[key].trim());
  }
  const api = {advance, deadzone, importParts, checkRelease};
  if (typeof module !== "undefined") module.exports = api;
  else root.CertEngine = api;
})(globalThis);
