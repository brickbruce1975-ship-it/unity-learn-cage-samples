const test = require("node:test");
const assert = require("node:assert/strict");
const {tracks, cards} = require("../objectives.js");
const {advance, deadzone, importParts, checkRelease} = require("../engine.js");

test("every track has uniquely identified scenarios and a public source", () => {
  const codes = new Set(tracks.map(([id]) => id));
  assert.equal(codes.size, 10);
  assert.equal(new Set(cards.map(c => c.id)).size, cards.length);
  for (const [id,,url] of tracks) {
    assert.match(url, /^https:\/\//);
    assert(cards.filter(c => c.tracks.includes(id)).length >= 7);
  }
  for (const c of cards) {
    assert(c.tracks.every(code => codes.has(code)));
    assert.equal(new Set(c.answers).size, 3);
    assert.equal(typeof c.answers[c.correct], "string");
    assert(c.why.length > 20);
  }
});

test("round can score only while running and resets only after finish", () => {
  const ready = {phase:"ready", score:0};
  assert.throws(() => advance(ready, "score", 1), /transition/);
  const running = advance(ready,"start");
  assert.throws(() => advance(running, "start"), /transition/);
  const scored = advance(running, "score", 3);
  assert.deepEqual(advance(scored, "finish"), {phase:"complete",score:3});
  assert.deepEqual(advance(advance(scored, "finish"), "reset"), ready);
  assert.equal(running.score, 0);
  assert.throws(() => advance(running,"score",1.5), /score/);
  assert.throws(() => advance({phase:"running",score:Number.MAX_SAFE_INTEGER},"score",1), /score/);
});

test("dead zone is continuous at the boundary and saturates at full travel", () => {
  assert.equal(deadzone(.2),0);
  assert.equal(deadzone(-.19),0);
  assert.equal(deadzone(-2),-1);
  assert.equal(deadzone(1),1);
  assert(Math.abs(deadzone(.6) - .5) < 1e-12);
  assert.throws(() => deadzone(0,1));
  assert.throws(() => deadzone(Infinity));
});

test("catalog rejects malformed, duplicate and invalid-mass entries", () => {
  const part = {id:"A-01",label:"Mount",massKg:1.2};
  const valid = importParts(JSON.stringify([part]));
  assert.equal(valid.get("A-01").massKg,1.2);
  for (const bad of [[part,{...part,id:" A-01 "}],[{...part,massKg:-1}],[{...part,massKg:"1"}],[],[null]]) {
    assert.throws(() => importParts(JSON.stringify(bad)));
  }
  assert.throws(() => importParts("["));
  assert.equal(valid.size,1);
});

test("release gate labels missing evidence even when build configuration is present", () => {
  const settings = {revision:"abc",target:"WebGL",editor:"6000.0.23f1",artifact:"index.html",evidence:""};
  assert.deepEqual(checkRelease(settings),["evidence"]);
  assert.deepEqual(checkRelease({...settings,evidence:"Chrome startup and input capture"}),[]);
});
