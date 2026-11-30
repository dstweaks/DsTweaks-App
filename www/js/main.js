"use strict";
var UI;
(function (UI) {
    const $ = (id) => document.getElementById(id);
    const CATEGORY_ORDER = ["Games", "Internet", "Speed", "Privacy"];
    const LINK_DISCORD = DS_CONFIG.discord;
    const LINK_STORE = DS_CONFIG.store;
    let tweaks = [];
    let selected = new Set();
    let applied = new Set();
    let system = null;
    let isBusy = false;
    let activeTab = "tweaks";
    let liveLoaded = false;
    let startupLoaded = false;
    let fortniteLoaded = false;
    let fortnitePath = "";
    let toastTimer = 0;
    let latestUpdate = null;
    let updateChecked = false;
    let updateChecking = false;
    const PAGE = {
        tweaks: {
            eyebrow: "OPTIMIZE",
            title: "Tweaks",
            subtitle: "Pick what you want. Apply once. Revert anytime."
        },
        live: {
            eyebrow: "FOCUS",
            title: "Live Mode",
            subtitle: "Close background apps and switch to maximum performance."
        },
        startup: {
            eyebrow: "BOOT",
            title: "Startup Apps",
            subtitle: "Choose what is allowed to launch with Windows."
        },
        fortnite: {
            eyebrow: "GAME",
            title: "Fortnite",
            subtitle: "A safe profile that never touches game files."
        },
        about: {
            eyebrow: "ABOUT",
            title: "About DS Tweaks",
            subtitle: "Lightweight, license-free and built to be reverted."
        }
    };
    function esc(value) {
        const map = {
            "&": "&amp;",
            "<": "&lt;",
            ">": "&gt;",
            '"': "&quot;",
            "'": "&#39;"
        };
        return String(value ?? "").replace(/[&<>"']/g, (ch) => map[ch]);
    }
    function log(message, level) {
        const box = $("log");
        const line = document.createElement("div");
        const time = document.createElement("span");
        time.className = "time";
        time.textContent = new Date().toLocaleTimeString([], { hour: "2-digit", minute: "2-digit", second: "2-digit" });
        const text = document.createElement("span");
        let cls = level || "info";
        if (!level) {
            if (message.indexOf("[OK]") === 0)
                cls = "ok";
            else if (message.indexOf("[FAIL]") === 0 || message.indexOf("[!]") === 0)
                cls = "fail";
            else if (message.indexOf("[START]") === 0 || message.indexOf("[INFO]") === 0)
                cls = "info";
        }
        text.className = cls;
        text.textContent = message;
        line.appendChild(time);
        line.appendChild(text);
        box.appendChild(line);
        while (box.children.length > 350)
            box.removeChild(box.firstChild);
        box.scrollTop = box.scrollHeight;
    }
    function toast(message, type = "success") {
        const el = $("toast");
        el.textContent = message;
        el.className = "toast show " + type;
        window.clearTimeout(toastTimer);
        toastTimer = window.setTimeout(() => {
            el.className = "toast";
        }, 4200);
    }
    function setBusy(value, text) {
        isBusy = value;
        $("busy").classList.toggle("hidden", !value);
        if (text)
            $("busy-text").textContent = text;
        updateSelectionUI();
    }
    function updateSelectionUI() {
        $("selected-count").textContent = String(selected.size);
        $("selected-note").textContent = selected.size === 1 ? "1 selected" : selected.size + " selected";
        const applyBtn = $("apply-btn");
        const revertBtn = $("revert-btn");
        applyBtn.disabled = isBusy || selected.size === 0;
        revertBtn.disabled = isBusy;
    }
    function unsupported(meta) {
        return !!(system && meta.minBuild && system.build < meta.minBuild);
    }
    function renderSystem() {
        if (!system) {
            $("sys-cpu").textContent = "Unavailable";
            $("sys-gpu").textContent = "Unavailable";
            $("sys-ram").textContent = "Unknown";
            $("sys-os").textContent = "Windows";
            return;
        }
        $("sys-cpu").textContent = system.cpu;
        $("sys-gpu").textContent = system.gpu;
        $("sys-ram").textContent = system.ram + " GB \u00b7 " + (system.laptop ? "Laptop" : "Desktop");
        $("sys-os").textContent = system.os;
        $("sys-cpu").title = system.cpu;
        $("sys-gpu").title = system.gpu;
        $("sys-os").title = system.os;
    }
    function renderTweaks() {
        const list = $("tweak-list");
        const groups = {};
        for (const meta of tweaks) {
            if (!groups[meta.category])
                groups[meta.category] = [];
            groups[meta.category].push(meta);
        }
        let html = "";
        for (const category of CATEGORY_ORDER) {
            const items = groups[category];
            if (!items || !items.length)
                continue;
            html += '<section class="tweak-group"><div class="group-head"><h2>' + esc(category) + "</h2></div><div class=\"tweak-grid\">";
            for (const meta of items) {
                const disabled = unsupported(meta);
                const isSelected = selected.has(meta.id);
                const isApplied = applied.has(meta.id);
                const classes = ["tweak-card"];
                if (isSelected)
                    classes.push("selected");
                if (isApplied)
                    classes.push("applied");
                if (disabled)
                    classes.push("disabled");
                html += '<button class="' + classes.join(" ") + '" data-id="' + esc(meta.id) + '"' + (disabled ? " disabled" : "") + ">";
                html += '<span class="tweak-check">' + (isSelected ? "&#10003;" : "") + "</span>";
                html += '<span class="tweak-content">';
                html += '<span class="tweak-title">' + esc(meta.title);
                if (isApplied)
                    html += '<span class="badge applied">Applied</span>';
                html += "</span>";
                html += '<span class="tweak-desc">' + esc(meta.description) + "</span>";
                const badges = [];
                if (meta.restart)
                    badges.push('<span class="badge warn">Restart</span>');
                if (disabled)
                    badges.push('<span class="badge off">Unsupported Windows build</span>');
                if (badges.length)
                    html += '<span class="tweak-badges">' + badges.join("") + "</span>";
                html += "</span></button>";
            }
            html += "</div></section>";
        }
        list.innerHTML = html;
        updateSelectionUI();
    }
    function applyPreset(name, rerender = true) {
        selected.clear();
        if (name !== "none") {
            for (const meta of tweaks) {
                if (!unsupported(meta) && meta.presets.indexOf(name) >= 0)
                    selected.add(meta.id);
            }
        }
        if (rerender)
            renderTweaks();
        else
            updateSelectionUI();
    }
    function switchTab(tab) {
        activeTab = tab;
        document.querySelectorAll(".nav-item").forEach((btn) => {
            btn.classList.toggle("active", btn.dataset.tab === tab);
        });
        document.querySelectorAll(".panel").forEach((panel) => {
            panel.classList.toggle("active", panel.id === "panel-" + tab);
        });
        const page = PAGE[tab] || PAGE.tweaks;
        $("page-eyebrow").textContent = page.eyebrow;
        $("page-title").textContent = page.title;
        $("page-subtitle").textContent = page.subtitle;
        $("topbar-actions").classList.toggle("hidden", tab !== "tweaks");
        $("preset-row").classList.toggle("hidden", tab !== "tweaks");
        if (tab === "live") {
            liveLoaded = true;
            void loadLive();
        }
        else if (tab === "startup" && !startupLoaded) {
            startupLoaded = true;
            void loadStartup();
        }
        else if (tab === "fortnite" && !fortniteLoaded) {
            fortniteLoaded = true;
            void loadFortnite();
        }
        else if (tab === "about" && !updateChecked) {
            updateChecked = true;
            void checkForUpdates();
        }
    }
    function versionParts(value) {
        return String(value || "")
            .replace(/^v/i, "")
            .split(/[^0-9]+/)
            .filter((part) => part.length > 0)
            .map((part) => Number(part) || 0);
    }
    function isNewerVersion(latest, current) {
        const a = versionParts(latest);
        const b = versionParts(current);
        const length = Math.max(a.length, b.length);
        for (let i = 0; i < length; i++) {
            const x = a[i] || 0;
            const y = b[i] || 0;
            if (x > y)
                return true;
            if (x < y)
                return false;
        }
        return false;
    }
    async function checkForUpdates() {
        if (updateChecking)
            return;
        updateChecking = true;
        const button = $("check-updates");
        const status = $("update-status");
        const download = $("download-update");
        const release = $("open-release");
        button.disabled = true;
        status.textContent = "Checking GitHub...";
        download.classList.add("hidden");
        release.classList.add("hidden");
        try {
            const result = await DS.checkUpdates(DS_CONFIG.githubRepo);
            if (!result.ok || !result.update) {
                const error = String(result.error || "unknown error");
                if (/not found/i.test(error)) {
                    status.textContent = "No GitHub release has been published yet.";
                }
                else {
                    status.textContent = "Could not check for updates: " + error;
                }
                log("[!] Update check: " + error, "fail");
                return;
            }
            latestUpdate = result.update;
            if (isNewerVersion(latestUpdate.tag, DS_CONFIG.version)) {
                status.innerHTML = "Update available: <strong>" + esc(latestUpdate.tag) + "</strong>" +
                    (latestUpdate.name ? " \u2014 " + esc(latestUpdate.name) : "");
                download.classList.remove("hidden");
                release.classList.remove("hidden");
                log("[INFO] GitHub update available: " + latestUpdate.tag, "info");
            }
            else {
                status.textContent = "You are on the latest version (v" + DS_CONFIG.version + ").";
                log("[INFO] No update available. Current version: v" + DS_CONFIG.version + ".", "info");
            }
        }
        catch (e) {
            status.textContent = "Could not check for updates: " + e;
            log("[!] Update check failed: " + e, "fail");
        }
        finally {
            button.disabled = false;
            updateChecking = false;
        }
    }
    async function downloadUpdate() {
        if (isBusy)
            return;
        if (!latestUpdate || !latestUpdate.assetUrl) {
            toast("No downloadable asset found. Open the release page.", "error");
            return;
        }
        setBusy(true, "Downloading update...");
        try {
            const path = await DS.downloadUpdate(latestUpdate.assetUrl, latestUpdate.assetName);
            log("[OK] Downloaded update to " + path, "ok");
            toast("Update downloaded to your Downloads folder.", "success");
        }
        catch (e) {
            log("[!] Download failed: " + e, "fail");
            toast("Update download failed. Check Activity.", "error");
        }
        finally {
            setBusy(false);
        }
    }
    async function applySelected() {
        if (isBusy)
            return;
        if (!selected.size) {
            toast("Select at least one tweak.", "error");
            return;
        }
        const ids = Array.from(selected);
        setBusy(true, "Applying selected tweaks...");
        try {
            const result = await DS.apply(ids);
            for (const line of result.log || [])
                log(String(line));
            if (result.error)
                log("[!] " + result.error, "fail");
            const status = await DS.getStatus();
            applied = new Set(status.applied);
            renderTweaks();
            if (result.ok)
                toast("Applied. A restart may be needed.", "success");
            else
                toast("Some tweaks failed. Check Activity.", "error");
        }
        catch (e) {
            log("[!] " + e, "fail");
            toast("Apply failed. Check Activity.", "error");
        }
        finally {
            setBusy(false);
        }
    }
    async function confirmRevert() {
        try {
            const result = await Neutralino.os.showMessageBox("Revert all", "Restore every backed-up setting to its previous value?", "YES_NO", "QUESTION");
            return String(result).toUpperCase() === "YES";
        }
        catch {
            return window.confirm("Restore every backed-up setting to its previous value?");
        }
    }
    async function revertAll() {
        if (isBusy)
            return;
        if (!(await confirmRevert()))
            return;
        setBusy(true, "Restoring previous settings...");
        try {
            const result = await DS.revertAll();
            for (const line of result.log || [])
                log(String(line));
            if (result.error)
                log("[!] " + result.error, "fail");
            const status = await DS.getStatus();
            applied = new Set(status.applied);
            renderTweaks();
            if (result.ok)
                toast("Previous settings restored.", "success");
            else
                toast("Some settings could not be restored. Check Activity.", "error");
        }
        catch (e) {
            log("[!] " + e, "fail");
            toast("Revert failed. Check Activity.", "error");
        }
        finally {
            setBusy(false);
        }
    }
    async function loadLive() {
        const list = $("live-list");
        try {
            const status = await DS.liveStatus();
            $("live-status").textContent = status.active
                ? "Live mode: ON \u2014 previous power plan saved"
                : "Live mode: off";
            const procs = await DS.listProcesses();
            if (!procs.length) {
                list.innerHTML = '<div class="empty">No closeable apps with a visible window right now.</div>';
                return;
            }
            list.innerHTML = procs.map((p) => '<label class="row-item">' +
                '<input type="checkbox" data-pid="' + Number(p.pid) + '">' +
                '<span class="row-main"><strong>' + esc(p.name) + '</strong><small>' + esc(p.title) + '</small></span>' +
                '<span class="row-meta">' + Number(p.memory) + " MB</span>" +
                "</label>").join("");
        }
        catch (e) {
            list.innerHTML = '<div class="empty">Could not load the process list.</div>';
            log("[!] " + e, "fail");
        }
    }
    async function startLive() {
        if (isBusy)
            return;
        const pids = Array.from(document.querySelectorAll("#live-list input[data-pid]:checked"))
            .map((el) => Number(el.dataset.pid))
            .filter((n) => n > 0);
        setBusy(true, "Starting live mode...");
        try {
            const result = await DS.startLive(pids);
            for (const line of result.log || [])
                log(String(line));
            if (result.error)
                log("[!] " + result.error, "fail");
            await loadLive();
            if (result.ok)
                toast("Live mode is on.", "success");
            else
                toast("Live mode had a problem. Check Activity.", "error");
        }
        catch (e) {
            log("[!] " + e, "fail");
            toast("Live mode failed. Check Activity.", "error");
        }
        finally {
            setBusy(false);
        }
    }
    async function endLive() {
        if (isBusy)
            return;
        setBusy(true, "Ending live mode...");
        try {
            const result = await DS.endLive();
            for (const line of result.log || [])
                log(String(line));
            if (result.error)
                log("[!] " + result.error, "fail");
            await loadLive();
            if (result.ok)
                toast("Live mode ended.", "success");
            else
                toast("Could not end live mode cleanly. Check Activity.", "error");
        }
        catch (e) {
            log("[!] " + e, "fail");
            toast("End live mode failed. Check Activity.", "error");
        }
        finally {
            setBusy(false);
        }
    }
    async function loadStartup() {
        const list = $("startup-list");
        try {
            const apps = await DS.listStartup();
            if (!apps.length) {
                list.innerHTML = '<div class="empty">No startup apps found.</div>';
                return;
            }
            list.innerHTML = apps.map((a) => '<label class="row-item">' +
                '<input type="checkbox" data-approved="' + esc(a.approved) + '" data-name="' + esc(a.name) + '" data-orig="' + (a.enabled ? "true" : "false") + '"' + (a.enabled ? " checked" : "") + ">" +
                '<span class="row-main"><strong>' + esc(a.name.replace(/\.lnk$/i, "")) + '</strong><small>' + esc(a.scope) + '</small></span>' +
                '<span class="row-meta">' + (a.enabled ? "On" : "Off") + "</span>" +
                "</label>").join("");
        }
        catch (e) {
            list.innerHTML = '<div class="empty">Could not load startup apps.</div>';
            log("[!] " + e, "fail");
        }
    }
    async function saveStartup() {
        if (isBusy)
            return;
        const inputs = Array.from(document.querySelectorAll("#startup-list input[data-approved]"));
        const changes = [];
        for (const input of inputs) {
            const orig = input.dataset.orig === "true";
            if (input.checked !== orig) {
                changes.push({
                    approved: input.dataset.approved,
                    name: input.dataset.name,
                    enabled: input.checked
                });
            }
        }
        if (!changes.length) {
            log("[INFO] No startup changes.", "info");
            toast("No startup changes.", "success");
            return;
        }
        setBusy(true, "Saving startup changes...");
        try {
            const result = await DS.saveStartup(changes);
            for (const line of result.log || [])
                log(String(line));
            if (result.error)
                log("[!] " + result.error, "fail");
            await loadStartup();
            if (result.ok)
                toast("Startup changes saved.", "success");
            else
                toast("Some startup changes failed. Check Activity.", "error");
        }
        catch (e) {
            log("[!] " + e, "fail");
            toast("Startup save failed. Check Activity.", "error");
        }
        finally {
            setBusy(false);
        }
    }
    async function loadFortnite() {
        try {
            fortnitePath = await DS.findFortnite();
            $("fortnite-status").textContent = fortnitePath
                ? "Fortnite found: " + fortnitePath
                : "Fortnite was not found through Epic. Priority and Game Mode still work; the GPU preference needs the game installed.";
        }
        catch (e) {
            $("fortnite-status").textContent = "Could not look for Fortnite.";
            log("[!] " + e, "fail");
        }
    }
    async function applyFortnite() {
        if (isBusy)
            return;
        const settings = {
            priority: $("fn-priority").checked,
            gpu: $("fn-gpu").checked,
            gameMode: $("fn-gamemode").checked
        };
        setBusy(true, "Applying Fortnite profile...");
        try {
            const result = await DS.applyFortnite(settings, fortnitePath || undefined);
            for (const line of result.log || [])
                log(String(line));
            if (result.error)
                log("[!] " + result.error, "fail");
            if (result.ok)
                toast("Fortnite profile applied.", "success");
            else
                toast("Fortnite profile had a problem. Check Activity.", "error");
        }
        catch (e) {
            log("[!] " + e, "fail");
            toast("Fortnite profile failed. Check Activity.", "error");
        }
        finally {
            setBusy(false);
        }
    }
    async function createRestorePoint() {
        if (isBusy)
            return;
        setBusy(true, "Creating a restore point...");
        try {
            const result = await DS.createRestorePoint();
            for (const line of result.log || [])
                log(String(line));
            if (result.error)
                log("[!] " + result.error, "fail");
            if (result.ok)
                toast("Restore point created.", "success");
            else
                toast("Could not create a restore point. Check Activity.", "error");
        }
        catch (e) {
            log("[!] " + e, "fail");
            toast("Restore point failed. Check Activity.", "error");
        }
        finally {
            setBusy(false);
        }
    }
    async function openLink(url) {
        try {
            await DS.openLink(url);
        }
        catch (e) {
            log("[!] Could not open link: " + e, "fail");
            toast("Could not open the link.", "error");
        }
    }
    function wire() {
        document.querySelectorAll(".nav-item").forEach((btn) => {
            btn.addEventListener("click", () => switchTab(btn.dataset.tab || "tweaks"));
        });
        document.querySelectorAll(".pill").forEach((btn) => {
            btn.addEventListener("click", () => applyPreset(btn.dataset.preset || "none"));
        });
        $("apply-btn").addEventListener("click", () => void applySelected());
        $("revert-btn").addEventListener("click", () => void revertAll());
        $("clear-log").addEventListener("click", () => {
            $("log").innerHTML = "";
        });
        $("open-discord").addEventListener("click", () => void openLink(LINK_DISCORD));
        $("open-store").addEventListener("click", () => void openLink(LINK_STORE));
        $("open-discord-2").addEventListener("click", () => void openLink(LINK_DISCORD));
        $("open-store-2").addEventListener("click", () => void openLink(LINK_STORE));
        $("live-refresh").addEventListener("click", () => void loadLive());
        $("live-start").addEventListener("click", () => void startLive());
        $("live-end").addEventListener("click", () => void endLive());
        $("startup-refresh").addEventListener("click", () => void loadStartup());
        $("startup-save").addEventListener("click", () => void saveStartup());
        $("fn-apply").addEventListener("click", () => void applyFortnite());
        $("restore-point").addEventListener("click", () => void createRestorePoint());
        $("check-updates").addEventListener("click", () => void checkForUpdates());
        $("download-update").addEventListener("click", () => void downloadUpdate());
        $("open-release").addEventListener("click", () => {
            if (latestUpdate && latestUpdate.url)
                void openLink(latestUpdate.url);
        });
        $("tweak-list").addEventListener("click", (event) => {
            const target = event.target;
            const card = target.closest(".tweak-card");
            if (!card || card.disabled)
                return;
            const id = card.dataset.id;
            if (!id)
                return;
            if (selected.has(id))
                selected.delete(id);
            else
                selected.add(id);
            renderTweaks();
        });
        $("startup-list").addEventListener("change", (event) => {
            const input = event.target;
            if (input && input.type === "checkbox") {
                const row = input.closest(".row-item");
                if (row) {
                    const meta = row.querySelector(".row-meta");
                    if (meta)
                        meta.textContent = input.checked ? "On" : "Off";
                }
            }
        });
        window.addEventListener("error", (event) => {
            log("[!] " + (event.message || "UI error"), "fail");
        });
        window.addEventListener("unhandledrejection", (event) => {
            log("[!] " + (event.reason || "Unhandled promise rejection"), "fail");
        });
    }
    async function boot() {
        setBusy(true, "Starting DS Tweaks...");
        try {
            Neutralino.init();
            Neutralino.events.on("windowClose", () => Neutralino.app.exit());
            wire();
            await DS.init();
            tweaks = DS.getTweaks();
            const status = await DS.getStatus();
            applied = new Set(status.applied);
            try {
                system = await DS.getSystemInfo();
            }
            catch (e) {
                system = null;
                log("[!] Could not read system information: " + e, "fail");
            }
            renderSystem();
            $("app-version").textContent = DS_CONFIG.version;
            const defaultPreset = system && system.ram > 0 && system.ram <= 8 ? "weak" : "gamer";
            applyPreset(defaultPreset, false);
            renderTweaks();
            switchTab("tweaks");
            log("DS Tweaks is ready. No key, no license, no telemetry.", "info");
            if (system)
                log("Detected " + system.cpu + " / " + system.gpu + " / " + system.ram + " GB RAM.", "info");
        }
        catch (e) {
            log("[!] Startup failed: " + e, "fail");
            toast("DS Tweaks could not start. Check Activity.", "error");
        }
        finally {
            setBusy(false);
        }
    }
    boot();
})(UI || (UI = {}));
