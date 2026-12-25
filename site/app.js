const $ = (s) => document.querySelector(s),
  paper = $("#paper"),
  canvas = $("canvas"),
  ctx = canvas.getContext("2d");
canvas.width = 1600;
canvas.height = 800;
const eraser = document.createElement("div");
eraser.className = "eraser-preview";
eraser.hidden = true;
paper.append(eraser);
function previewEraser(e) {
  if (tool !== 3) return;
  const [x, y] = point(e);
  eraser.style.left = x / 16 + "%";
  eraser.style.top = y / 8 + "%";
  eraser.hidden = false;
}
paper.onpointerleave = () => (eraser.hidden = true);
const home = [
  [11, 95],
  [23, 97],
  [36, 85],
  [65, 96],
  [50, 88],
  [87, 76],
];
let tool = 0,
  color = "black",
  drag,
  history = [],
  playing = false,
  audio,
  timer,
  step = 0;
const pets = ["Rammy", "Cheddar", "Mochi", "Clover", "Sunny", "Biscuit"].map(
  (name, i) => {
    const b = document.createElement("button");
    b.className = "pet";
    b.title = name;
    b.setAttribute("aria-label", name);
    b.style.backgroundImage = "url(" + name.toLowerCase() + ".png)";
    b.onclick = () => {
      if (!b.moved) {
        b.until = performance.now() + 1200;
        hint(name + " loves you!");
      }
      b.moved = false;
    };
    paper.append(b);
    return b;
  },
);
function hint(t) {
  $("#hint").textContent = t;
}
function place(b, x, y) {
  b.style.left = Math.max(8, Math.min(92, x)) + "%";
  b.style.top = Math.max(21, Math.min(100, y)) + "%";
}
function reset() {
  drag = null;
  ctx.clearRect(0, 0, 1600, 800);
  history = [];
  select(0);
}
function animate(t) {
  pets.forEach((b, i) => {
    let f = b.until > t ? 17 : playing ? Math.floor(t / 62.5 + i * 2) % 16 : 16;
    b.style.backgroundPosition = (f / 17) * 100 + "% 0";
  });
  requestAnimationFrame(animate);
}
requestAnimationFrame(animate);
const icons = [
  "M5 2L5 21L10 16L14 23L18 21L14 14L21 14Z",
  "M2 22L4 15L17 2L22 7L9 20Z M4 15L9 20M14 5L19 10",
  "M3 21Q8 22 11 15L8 12Q3 12 3 21ZM8 12L19 2L22 4L11 15Z",
  "M2 15L14 3L22 11L12 21H8ZM7 10L16 18",
  "M3 21L21 3",
  "M3 5H21V19H3Z",
  "M2 12A10 8 0 1 0 22 12A10 8 0 1 0 2 12",
  "M12 21L3 12C-2 2 9 2 12 8C15 2 26 2 21 12Z",
];
const labels = [
  "Move pets",
  "Pencil",
  "Brush",
  "Eraser",
  "Line",
  "Rectangle",
  "Oval",
  "Hearts",
];
function select(i) {
  tool = i;
  eraser.hidden = true;
  paper.classList.toggle("drawing", !!i);
  [...$("#tools").children].forEach((el, j) =>
    el.classList.toggle("active", i === j),
  );
  hint(
    i === 3
      ? "Erase the scene. Undo brings it back."
      : i
        ? labels[i] + " selected. Draw on the canvas."
        : "Drag a pet or click for hearts!",
  );
}
icons.forEach((d, i) => {
  let b = document.createElement("button");
  b.title = labels[i];
  b.setAttribute("aria-label", b.title);
  b.innerHTML =
    '<svg viewBox="0 0 24 24"><path stroke="black" stroke-width="1.8" fill="' +
    ["white", "gold", "#429bf0", "pink", "none", "none", "none", "#ff527a"][i] +
    '" d="' +
    d +
    '"/></svg>';
  b.onclick = () => select(i);
  $("#tools").append(b);
});
for (let c of [
  "black",
  "white",
  "gray",
  "silver",
  "maroon",
  "red",
  "orange",
  "yellow",
  "green",
  "lime",
  "teal",
  "cyan",
  "navy",
  "blue",
  "purple",
  "magenta",
  "brown",
  "pink",
  "indigo",
  "violet",
  "darkgreen",
  "skyblue",
  "coral",
  "gold",
]) {
  let b = document.createElement("button");
  b.title = c;
  b.setAttribute("aria-label", c);
  b.style.background = c;
  b.onclick = () => {
    color = c;
    $("#colors .selected")?.classList.remove("selected");
    b.className = "selected";
    if (!tool || tool === 3) select(1);
  };
  $("#colors").append(b);
}
$("#colors button").className = "selected";
pets.forEach((b, i) => place(b, ...home[i]));
reset();
function point(e) {
  let r = canvas.getBoundingClientRect();
  return [
    ((e.clientX - r.left) * 1600) / r.width,
    ((e.clientY - r.top) * 800) / r.height,
  ];
}
paper.onpointerdown = (e) => {
  if (drag) return;
  previewEraser(e);
  const [x, y] = point(e),
    b = e.target.closest(".pet");
  if (!tool && !b) return;
  e.target.setPointerCapture(e.pointerId);
  drag = { x, y, b, id: e.pointerId };
  if (b) {
    b.moved = false;
    drag.dx = parseFloat(b.style.left) - x / 16;
    drag.dy = parseFloat(b.style.top) - y / 8;
    return;
  }
  history.push(ctx.getImageData(0, 0, 1600, 800));
  if (history.length > 15) history.shift();
  draw(x, y);
};
function draw(x, y) {
  let a = drag.x,
    b = drag.y;
  if (tool >= 4) ctx.putImageData(history.at(-1), 0, 0);
  ctx.save();
  ctx.strokeStyle = ctx.fillStyle = color;
  ctx.lineWidth = tool === 3 ? 40 : tool === 2 ? 16 : 5;
  ctx.lineCap = "round";
  if (tool === 3) ctx.strokeStyle = "white";
  ctx.beginPath();
  if (tool === 5) ctx.rect(a, b, x - a, y - b);
  else if (tool === 6)
    ctx.ellipse(
      (a + x) / 2,
      (b + y) / 2,
      Math.abs(a - x) / 2,
      Math.abs(b - y) / 2,
      0,
      0,
      7,
    );
  else if (tool === 7) {
    ctx.font = "60px Arial";
    ctx.fillText("♥", x - 17, y + 18);
  } else {
    ctx.moveTo(a, b);
    ctx.lineTo(x + 0.001, y);
  }
  ctx.stroke();
  ctx.restore();
  if (tool < 4) {
    drag.x = x;
    drag.y = y;
  }
}
paper.onpointermove = (e) => {
  previewEraser(e);
  if (!drag || drag.id !== e.pointerId) return;
  const [x, y] = point(e);
  if (!drag.b) return draw(x, y);
  if (Math.hypot(x - drag.x, y - drag.y) > 6) {
    drag.b.moved = true;
    place(drag.b, x / 16 + drag.dx, y / 8 + drag.dy);
  }
};
paper.onpointerup = paper.onpointercancel = (e) => {
  if (e.pointerType !== "mouse") eraser.hidden = true;
  if (drag?.id === e.pointerId) drag = null;
};
$("#undo").onclick = () => {
  if (!drag && history.length) ctx.putImageData(history.pop(), 0, 0);
};
document.addEventListener("keydown", (e) => {
  if (
    (e.ctrlKey || e.metaKey) &&
    e.key.toLowerCase() === "z" &&
    !e.shiftKey &&
    !dialog.open &&
    !$("#paint").hidden
  ) {
    e.preventDefault();
    $("#undo").click();
  }
});
$("#reset").onclick = reset;
function beat() {
  const n = [72, 76, 79, 83, 81, 79, 76, 74, 69, 72, 76, 79, 74, 71, 67, 71][
    step % 16
  ];
  const tone = (m, v, d) => {
    let o = audio.createOscillator(),
      g = audio.createGain(),
      t = audio.currentTime;
    o.type = "triangle";
    o.frequency.value = 440 * 2 ** ((m - 69) / 12);
    g.gain.setValueAtTime(v, t);
    g.gain.exponentialRampToValueAtTime(0.0001, t + d);
    o.connect(g).connect(audio.destination);
    o.start();
    o.stop(t + d);
  };
  tone(n, 0.13, 0.23);
  if (step % 2 === 0)
    tone([48, 53, 45, 43][Math.floor((step % 16) / 4)], 0.22, 0.42);
  step++;
}
$("#dance").onclick = () => {
  audio ??= new AudioContext();
  audio.resume();
  playing = !playing;
  if (playing) {
    beat();
    timer = setInterval(beat, 250);
  } else clearInterval(timer);
  $("#dance").textContent = playing ? "Ⅱ Pause music" : "▶ Play music";
};
const dialog = $("dialog");
async function updateDownloadLabel(link) {
  try {
    const response = await fetch(
      "https://api.github.com/repos/okmikaelaok/desktop-dancing-pets/releases/latest",
      {
        cache: "no-store",
        credentials: "omit",
        referrerPolicy: "no-referrer",
        signal: AbortSignal.timeout(5000),
      },
    );
    if (!response.ok) return;
    const release = await response.json();
    if (
      release.draft ||
      release.prerelease ||
      !/^v[0-9]+[.][0-9]+[.][0-9]+$/.test(release.tag_name)
    )
      return;
    if (
      release.assets.some(
        (asset) =>
          asset.name === "Desktop-Dancing-Pets.zip" &&
          asset.state === "uploaded",
      )
    ) {
      link.textContent = "Download ZIP (" + release.tag_name + ")";
    } else {
      link.href =
        "https://github.com/okmikaelaok/desktop-dancing-pets/releases/latest";
      link.textContent = "Open downloads";
    }
  } catch {
    link.textContent = "Download ZIP";
  }
}

function show(content, title = "Desktop Dancing Pets") {
  $("#dialog-title").textContent = title;
  $("article").replaceChildren(content);
  dialog.showModal();
}
$("#privacy").onclick = () =>
  show($("#privacy-content").content.cloneNode(true), "Privacy Policy");
$("#download").onclick = (event) => {
  event.preventDefault();
  const content = $("#download-content").content.cloneNode(true);
  const link = content.querySelector(".download-actions a");
  link.href = event.currentTarget.href;
  updateDownloadLabel(link);
  link.onclick = content.querySelector("button").onclick = () => dialog.close();
  show(content, "Download for Windows");
};
$("#video").onclick = () => {
  if (playing) $("#dance").click();
  show(
    $("#video-content").content.cloneNode(true),
    "Desktop Dancing Pets [VIDEO]",
  );
};
dialog.onclose = () => dialog.querySelector("iframe")?.remove();
$("#about").onclick = () =>
  show(
    $("#about-content").content.cloneNode(true),
    "About Desktop Dancing Pets",
  );
$("#dismiss").onclick = () => dialog.close();
$("#extension").onclick = () =>
  show(
    "A browser extension is planned for people who want dancing pets without Windows. For now, you can play with all six pets right here.",
  );
$("#family").onclick = () => {
  show("Pick a pet to say hello!");
  $("article").append(document.createElement("br"));
  pets.forEach((b) => {
    let el = document.createElement("button");
    el.textContent = b.title;
    el.onclick = () => {
      dialog.close();
      select(0);
      b.moved = false;
      b.click();
    };
    $("article").append(el);
  });
};
$("#max").onclick = () => $("#paint").classList.toggle("big");
$("#min").onclick = $("#close").onclick = () => {
  if (playing) $("#dance").click();
  $("#paint").hidden = true;
  $("#restore").hidden = false;
};
$("#restore").onclick = () => {
  $("#paint").hidden = false;
  $("#restore").hidden = true;
};
