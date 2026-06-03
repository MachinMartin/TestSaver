// ── State ──────────────────────────────────────────────────
let allResults = [];
let selectedIds = new Set();

// ── Base URL ───────────────────────────────────────────────
function getBase() {
  const port = document.getElementById("port").value || "7158";
  return `https://localhost:${port}/api/TestResults`;
}

// ── Load & Render ──────────────────────────────────────────
async function loadResults() {
  const status = document.getElementById("filter").value;
  const url = status ? `${getBase()}?status=${status}` : getBase();
  const tbody = document.getElementById("tbody");
  const errEl = document.getElementById("error");

  errEl.textContent = "";
  tbody.innerHTML = '<tr><td colspan="7" class="empty">Loading...</td></tr>';
  selectedIds.clear();
  updateAnalyzeButton();

  try {
    const res = await fetch(url);
    if (!res.ok) throw new Error(`HTTP ${res.status}`);
    allResults = await res.json();

    if (!allResults.length) {
      tbody.innerHTML =
        '<tr><td colspan="7" class="empty">No results found</td></tr>';
      return;
    }

    renderRows();
  } catch (e) {
    errEl.textContent = `Could not connect to API. Is it running on the specified port? (${e.message})`;
    tbody.innerHTML = '<tr><td colspan="7" class="empty">No data</td></tr>';
  }
}

function renderRows() {
  document.getElementById("tbody").innerHTML = allResults
    .map(
      (r) => `
      <tr data-id="${r.id}" class="${selectedIds.has(r.id) ? "row-selected" : ""}">
        <td>
          <input
            type="checkbox"
            class="row-checkbox"
            data-id="${r.id}"
            ${selectedIds.has(r.id) ? "checked" : ""}
            onchange="toggleRow(this)"
          />
        </td>
        <td title="${r.testName}">${r.testName}</td>
        <td title="${r.suiteName}">${r.suiteName}</td>
        <td><span class="badge badge-${r.status.toLowerCase()}">${r.status}</span></td>
        <td>${r.durationMs} ms</td>
        <td title="${r.errorMessage || ""}">${r.errorMessage || "—"}</td>
        <td>${new Date(r.executedAt).toLocaleString()}</td>
      </tr>`,
    )
    .join("");
}

// ── Selection ──────────────────────────────────────────────
function toggleRow(checkbox) {
  const id = checkbox.dataset.id;
  const row = checkbox.closest("tr");

  if (checkbox.checked) {
    selectedIds.add(id);
    row.classList.add("row-selected");
  } else {
    selectedIds.delete(id);
    row.classList.remove("row-selected");
  }

  syncSelectAll();
  updateAnalyzeButton();
}

function toggleSelectAll(master) {
  document.querySelectorAll("#tbody .row-checkbox").forEach((cb) => {
    cb.checked = master.checked;
    const row = cb.closest("tr");
    if (master.checked) {
      selectedIds.add(cb.dataset.id);
      row.classList.add("row-selected");
    } else {
      selectedIds.delete(cb.dataset.id);
      row.classList.remove("row-selected");
    }
  });
  updateAnalyzeButton();
}

function syncSelectAll() {
  const checkboxes = [...document.querySelectorAll("#tbody .row-checkbox")];
  const master = document.getElementById("select-all");
  const allChecked = checkboxes.every((cb) => cb.checked);
  const noneChecked = checkboxes.every((cb) => !cb.checked);
  master.checked = allChecked;
  master.indeterminate = !allChecked && !noneChecked;
}

function updateAnalyzeButton() {
  const btn = document.getElementById("btn-analyze");
  const countEl = document.getElementById("analyze-count");
  const n = selectedIds.size;

  btn.disabled = n === 0;
  countEl.textContent = n > 0 ? `(${n})` : "";
}

// ── Analysis ───────────────────────────────────────────────
async function runAnalysis() {
  const ids = [...selectedIds];

  // Open modal and show loading
  document.getElementById("analysis-result").style.display = "none";
  document.getElementById("analysis-error").textContent = "";
  document.getElementById("analysis-loading").style.display = "flex";
  document.getElementById("analysis-modal").classList.add("open");

  try {
    const res = await fetch(`${getBase()}/analyze`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ testResultIds: ids }),
    });

    if (!res.ok) {
      const err = await res.json().catch(() => ({}));
      throw new Error(err.message || `HTTP ${res.status}`);
    }

    const data = await res.json();
    renderResult(data.analysis);
  } catch (e) {
    document.getElementById("analysis-error").textContent =
      `Analysis failed: ${e.message}`;
  } finally {
    document.getElementById("analysis-loading").style.display = "none";
  }
}

function renderResult(text) {
  const contentEl = document.getElementById("result-content");
  const resultEl = document.getElementById("analysis-result");

  contentEl.innerHTML = text
    .split(/\n{2,}/)
    .map((p) => p.trim())
    .filter(Boolean)
    .map((p) => `<p>${p.split("\n").join("<br>")}</p>`)
    .join("");

  resultEl.style.display = "block";
}

function closeAnalysisModal() {
  document.getElementById("analysis-modal").classList.remove("open");
}

function copyResult() {
  const text = document.getElementById("result-content").innerText;
  navigator.clipboard.writeText(text).then(() => {
    const btn = document.querySelector(".result-toolbar .btn");
    const orig = btn.innerHTML;
    btn.innerHTML = '<i class="ti ti-check"></i> Copied!';
    btn.style.color = "var(--passed)";
    setTimeout(() => {
      btn.innerHTML = orig;
      btn.style.color = "";
    }, 1600);
  });
}

// ── Events ─────────────────────────────────────────────────
document.getElementById("filter").addEventListener("change", loadResults);

document.addEventListener("keydown", (e) => {
  if (e.key === "Escape") closeAnalysisModal();
});

loadResults();
