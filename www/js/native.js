"use strict";
var DS;
(function (DS) {
    const CATALOG = [
        {
            id: "powerplan",
            category: "Games",
            title: "Maximum performance power plan",
            description: "High Performance on laptops and Ultimate Performance on desktops. Keeps clocks high while gaming.",
            presets: ["gamer"]
        },
        {
            id: "gamemode",
            category: "Games",
            title: "Enable Game Mode",
            description: "Windows prioritizes the game in the foreground and holds back background work while you play.",
            presets: ["safe", "gamer", "weak"]
        },
        {
            id: "gamedvr",
            category: "Games",
            title: "Disable Xbox background recording",
            description: "Stops the quiet Game DVR background capture. Game Bar itself is not removed.",
            presets: ["safe", "gamer", "weak"]
        },
        {
            id: "gamepriority",
            category: "Games",
            title: "High priority for games",
            description: "Raises the Windows multimedia Games task priority and SystemResponsiveness. Needs a restart.",
            presets: ["gamer"],
            restart: true
        },
        {
            id: "hags",
            category: "Games",
            title: "Hardware-accelerated GPU scheduling",
            description: "Lets the GPU manage its own scheduling. Helps on newer NVIDIA/AMD cards; needs a restart.",
            presets: ["gamer"],
            restart: true,
            minBuild: 19041
        },
        {
            id: "mouse",
            category: "Games",
            title: "Disable mouse acceleration",
            description: "Raw 1:1 pointer input for consistent aim. Sign out or restart after applying.",
            presets: ["gamer"],
            restart: true
        },
        {
            id: "network",
            category: "Internet",
            title: "Disable network throttling",
            description: "Stops Windows from throttling the network while multimedia is playing. Needs a restart.",
            presets: ["gamer"],
            restart: true
        },
        {
            id: "dns",
            category: "Internet",
            title: "Flush DNS cache",
            description: "Clears stale DNS records. Safe, useful when a site or game will not connect. Nothing to revert.",
            presets: ["safe", "gamer", "weak"]
        },
        {
            id: "startupdelay",
            category: "Speed",
            title: "Remove startup app delay",
            description: "Windows normally waits about 10 seconds before launching startup apps. This removes that delay.",
            presets: ["safe", "gamer", "weak"]
        },
        {
            id: "menudelay",
            category: "Speed",
            title: "Faster menus",
            description: "Cuts the menu open delay from 400 ms to 100 ms.",
            presets: ["safe", "gamer", "weak"],
            restart: true
        },
        {
            id: "visualfx",
            category: "Speed",
            title: "Visual effects: best performance",
            description: "Turns off window and taskbar animations, and sets Windows to prioritize performance.",
            presets: ["weak"],
            restart: true
        },
        {
            id: "transparency",
            category: "Speed",
            title: "Disable transparency",
            description: "Removes translucent window effects. Noticeable on integrated graphics and low-end PCs.",
            presets: ["weak"]
        },
        {
            id: "backgroundapps",
            category: "Speed",
            title: "Stop background Store apps",
            description: "Prevents Store apps from running in the background when closed. Saves memory.",
            presets: ["weak"]
        },
        {
            id: "tempclean",
            category: "Speed",
            title: "Clean temporary files",
            description: "Deletes the contents of the user and Windows Temp folders. Files in use are skipped. Cannot be undone.",
            presets: ["safe", "gamer", "weak"]
        },
        {
            id: "tips",
            category: "Privacy",
            title: "Disable Windows tips and suggestions",
            description: "Turns off suggested apps, tips and promotional suggestions in Windows.",
            presets: ["safe", "gamer", "weak"]
        },
        {
            id: "adid",
            category: "Privacy",
            title: "Disable the advertising ID",
            description: "Stops apps from receiving a unique ID used to personalize ads.",
            presets: ["safe", "gamer", "weak"]
        }
    ];
    const SP = "HKLM:\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Multimedia\\SystemProfile";
    const CDM = "HKCU:\\Software\\Microsoft\\Windows\\CurrentVersion\\ContentDeliveryManager";
    const DEFS = {
        powerplan: { action: "power" },
        gamemode: {
            changes: [
                { path: "HKCU:\\Software\\Microsoft\\GameBar", name: "AutoGameModeEnabled", type: "DWord", value: 1 },
                { path: "HKCU:\\Software\\Microsoft\\GameBar", name: "AllowAutoGameMode", type: "DWord", value: 1 }
            ]
        },
        gamedvr: {
            changes: [
                { path: "HKCU:\\System\\GameConfigStore", name: "GameDVR_Enabled", type: "DWord", value: 0 },
                { path: "HKCU:\\Software\\Microsoft\\Windows\\CurrentVersion\\GameDVR", name: "AppCaptureEnabled", type: "DWord", value: 0 }
            ]
        },
        gamepriority: {
            changes: [
                { path: SP, name: "SystemResponsiveness", type: "DWord", value: 10 },
                { path: SP + "\\Tasks\\Games", name: "GPU Priority", type: "DWord", value: 8 },
                { path: SP + "\\Tasks\\Games", name: "Priority", type: "DWord", value: 6 },
                { path: SP + "\\Tasks\\Games", name: "Scheduling Category", type: "String", value: "High" },
                { path: SP + "\\Tasks\\Games", name: "SFIO Priority", type: "String", value: "High" }
            ]
        },
        hags: {
            changes: [
                { path: "HKLM:\\SYSTEM\\CurrentControlSet\\Control\\GraphicsDrivers", name: "HwSchMode", type: "DWord", value: 2 }
            ]
        },
        mouse: {
            changes: [
                { path: "HKCU:\\Control Panel\\Mouse", name: "MouseSpeed", type: "String", value: "0" },
                { path: "HKCU:\\Control Panel\\Mouse", name: "MouseThreshold1", type: "String", value: "0" },
                { path: "HKCU:\\Control Panel\\Mouse", name: "MouseThreshold2", type: "String", value: "0" }
            ]
        },
        network: {
            changes: [
                { path: SP, name: "NetworkThrottlingIndex", type: "DWord", value: -1 }
            ]
        },
        dns: { action: "dns" },
        startupdelay: {
            changes: [
                { path: "HKCU:\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Serialize", name: "StartupDelayInMSec", type: "DWord", value: 0 }
            ]
        },
        menudelay: {
            changes: [
                { path: "HKCU:\\Control Panel\\Desktop", name: "MenuShowDelay", type: "String", value: "100" }
            ]
        },
        visualfx: {
            changes: [
                { path: "HKCU:\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\VisualEffects", name: "VisualFXSetting", type: "DWord", value: 2 },
                { path: "HKCU:\\Control Panel\\Desktop\\WindowMetrics", name: "MinAnimate", type: "String", value: "0" },
                { path: "HKCU:\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced", name: "TaskbarAnimations", type: "DWord", value: 0 }
            ]
        },
        transparency: {
            changes: [
                { path: "HKCU:\\Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize", name: "EnableTransparency", type: "DWord", value: 0 }
            ]
        },
        backgroundapps: {
            changes: [
                { path: "HKCU:\\Software\\Microsoft\\Windows\\CurrentVersion\\BackgroundAccessApplications", name: "GlobalUserDisabled", type: "DWord", value: 1 },
                { path: "HKCU:\\Software\\Microsoft\\Windows\\CurrentVersion\\Search", name: "BackgroundAppGlobalToggle", type: "DWord", value: 0 }
            ]
        },
        tempclean: { action: "temp" },
        tips: {
            changes: [
                { path: CDM, name: "SubscribedContent-338389Enabled", type: "DWord", value: 0 },
                { path: CDM, name: "SubscribedContent-310093Enabled", type: "DWord", value: 0 },
                { path: CDM, name: "SubscribedContent-338388Enabled", type: "DWord", value: 0 },
                { path: CDM, name: "SystemPaneSuggestionsEnabled", type: "DWord", value: 0 },
                { path: CDM, name: "SilentInstalledAppsEnabled", type: "DWord", value: 0 },
                { path: CDM, name: "SoftLandingEnabled", type: "DWord", value: 0 }
            ]
        },
        adid: {
            changes: [
                { path: "HKCU:\\Software\\Microsoft\\Windows\\CurrentVersion\\AdvertisingInfo", name: "Enabled", type: "DWord", value: 0 }
            ]
        }
    };
    let dataDir = "";
    let tempDir = "";
    let backup = { entries: {}, applied: [] };
    let sysInfo = null;
    function joinPath(base, child) {
        return String(base).replace(/[\\/]+$/, "") + "\\" + child;
    }
    function backupPath() {
        return joinPath(dataDir, "backup.json");
    }
    function livePath() {
        return joinPath(dataDir, "live.json");
    }
    function uid() {
        return Date.now().toString(36) + "-" + Math.random().toString(36).slice(2, 8);
    }
    function psQuote(value) {
        return "'" + String(value).replace(/'/g, "''") + "'";
    }
    function normalizeType(type) {
        const t = String(type || "").toLowerCase();
        if (t === "dword")
            return "DWord";
        if (t === "qword")
            return "QWord";
        if (t === "expandstring")
            return "ExpandString";
        if (t === "multistring")
            return "MultiString";
        if (t === "binary")
            return "Binary";
        return "String";
    }
    function valueLiteral(type, value) {
        if (type === "DWord" || type === "QWord") {
            const n = Number(value);
            return String(Number.isFinite(n) ? n : 0);
        }
        if (type === "Binary") {
            let arr = [];
            if (Array.isArray(value)) {
                arr = value.map((v) => Number(v) || 0);
            }
            else if (value !== null && value !== undefined) {
                arr = String(value).split(/[,\s]+/).filter(Boolean).map((v) => Number(v) || 0);
            }
            return "([byte[]]@(" + arr.join(",") + "))";
        }
        if (type === "MultiString") {
            const arr = Array.isArray(value) ? value : [value ?? ""];
            return "@(" + arr.map((v) => psQuote(v)).join(",") + ")";
        }
        return psQuote(value ?? "");
    }
    function regSetCommand(change) {
        const path = psQuote(change.path);
        const name = psQuote(change.name);
        return "New-Item -Path " + path + " -Force | Out-Null; " +
            "New-ItemProperty -Path " + path + " -Name " + name +
            " -Value " + valueLiteral(change.type, change.value) +
            " -PropertyType " + change.type + " -Force | Out-Null";
    }
    function regRestoreCommand(entry) {
        if (!entry.existed) {
            return "if (Test-Path -LiteralPath " + psQuote(entry.path) + ") { " +
                "Remove-ItemProperty -LiteralPath " + psQuote(entry.path) +
                " -Name " + psQuote(entry.name) + " -ErrorAction SilentlyContinue }";
        }
        const type = normalizeType(entry.type);
        const path = psQuote(entry.path);
        return "New-Item -Path " + path + " -Force | Out-Null; " +
            "New-ItemProperty -Path " + path + " -Name " + psQuote(entry.name) +
            " -Value " + valueLiteral(type, entry.value) +
            " -PropertyType " + type + " -Force | Out-Null";
    }
    function powerPlanCommand(targetFile) {
        const writeResult = "@{ target = $targetGuid; created = $created } | ConvertTo-Json -Compress | " +
            "Set-Content -LiteralPath " + psQuote(targetFile) + " -Encoding UTF8";
        const ultimate = [
            "$targetGuid = ''",
            "$created = $false",
            "$out = (powercfg /list) -join [Environment]::NewLine",
            "$m = [regex]::Match($out, '([0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12})[^\\r\\n]*DS Ultimate')",
            "if ($m.Success) {",
            "  $targetGuid = $m.Groups[1].Value",
            "} else {",
            "  $dup = (powercfg -duplicatescheme e9a42b02-d5df-448d-aa00-03f14749eb61) -join ' '",
            "  $m2 = [regex]::Match($dup, '([0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12})')",
            "  if (-not $m2.Success) { throw 'Ultimate Performance is not available on this system.' }",
            "  $targetGuid = $m2.Groups[1].Value",
            "  powercfg -changename $targetGuid 'DS Ultimate' | Out-Null",
            "  $created = $true",
            "}",
            "powercfg /setactive $targetGuid | Out-Null",
            writeResult
        ].join("\r\n");
        if (sysInfo && sysInfo.laptop) {
            return [
                "$hp = '8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c'",
                "powercfg /setactive $hp 2>$null | Out-Null",
                "if ($LASTEXITCODE -eq 0) {",
                "  $targetGuid = $hp",
                "  $created = $false",
                "  " + writeResult.replace(/\r?\n/g, "\r\n  "),
                "} else {",
                ultimate.replace(/\r?\n/g, "\r\n  "),
                "}"
            ].join("\r\n");
        }
        return ultimate;
    }
    function tempCommand() {
        return [
            "$paths = @($env:TEMP, (Join-Path $env:WINDIR 'Temp'))",
            "foreach ($p in $paths) {",
            "  if (Test-Path -LiteralPath $p) {",
            "    Get-ChildItem -LiteralPath $p -Force -ErrorAction SilentlyContinue |",
            "      Remove-Item -Recurse -Force -ErrorAction SilentlyContinue",
            "  }",
            "}"
        ].join("\r\n");
    }
    async function runPowerShell(script) {
        const file = joinPath(tempDir, "ps-" + uid() + ".ps1");
        await Neutralino.filesystem.writeFile(file, script);
        try {
            const res = await Neutralino.os.execCommand('powershell.exe -NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File "' + file + '"');
            return {
                stdout: String(res.stdOut || ""),
                stderr: String(res.stdErr || ""),
                exitCode: Number(res.exitCode || 0)
            };
        }
        finally {
            await removeQuiet(file);
        }
    }
    async function removeQuiet(path) {
        try {
            await Neutralino.filesystem.remove(path);
        }
        catch { }
    }
    async function ensureDir(path) {
        try {
            await Neutralino.filesystem.createDirectory(path);
        }
        catch { }
    }
    function buildElevatedBody(steps, resultFile, logFile, title) {
        const lines = [];
        lines.push("$ErrorActionPreference = 'Stop'");
        lines.push("$failed = 0");
        lines.push("$messages = New-Object System.Collections.Generic.List[string]");
        lines.push("function Add-Log([string]$m) { [void]$messages.Add($m); try { Add-Content -LiteralPath " + psQuote(logFile) + " -Value $m -Encoding UTF8 -ErrorAction SilentlyContinue } catch {} }");
        lines.push("Add-Log " + psQuote("[START] " + title));
        for (const step of steps) {
            lines.push("try {");
            lines.push("  " + step.command.replace(/\r?\n/g, "\r\n  "));
            lines.push("  Add-Log " + psQuote("[OK] " + step.label));
            lines.push("} catch {");
            lines.push("  $failed++");
            lines.push("  Add-Log ('[FAIL] ' + " + psQuote(step.label) + " + ': ' + $_.Exception.Message)");
            lines.push("}");
        }
        lines.push("$obj = [ordered]@{ ok = ($failed -eq 0); failed = $failed; log = $messages }");
        lines.push("$obj | ConvertTo-Json -Compress -Depth 6 | Set-Content -LiteralPath " + psQuote(resultFile) + " -Encoding UTF8");
        lines.push("if ($failed -gt 0) { exit 1 }");
        return lines.join("\r\n");
    }
    async function runElevated(steps, title) {
        const id = uid();
        const scriptFile = joinPath(tempDir, "elev-" + id + ".ps1");
        const launcherFile = joinPath(tempDir, "launch-" + id + ".ps1");
        const resultFile = joinPath(tempDir, "result-" + id + ".json");
        const logFile = joinPath(tempDir, "log-" + id + ".txt");
        const body = buildElevatedBody(steps, resultFile, logFile, title);
        await Neutralino.filesystem.writeFile(scriptFile, body);
        const launcher = [
            "$ErrorActionPreference = 'Stop'",
            "try {",
            "  $argList = '-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File \"' + " + psQuote(scriptFile) + " + '\"'",
            "  $p = Start-Process -FilePath 'powershell.exe' -ArgumentList $argList -Verb RunAs -Wait -PassThru -WindowStyle Hidden",
            "  exit $p.ExitCode",
            "} catch {",
            "  $msg = $_.Exception.Message",
            "  @{ ok = $false; failed = 1; error = $msg; log = @('[FAIL] elevation: ' + $msg) } | ConvertTo-Json -Compress -Depth 5 | Set-Content -LiteralPath " + psQuote(resultFile) + " -Encoding UTF8",
            "  exit 1",
            "}"
        ].join("\r\n");
        await Neutralino.filesystem.writeFile(launcherFile, launcher);
        let result;
        try {
            const res = await Neutralino.os.execCommand('powershell.exe -NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File "' + launcherFile + '"');
            try {
                const text = String(await Neutralino.filesystem.readFile(resultFile)).replace(/^\uFEFF/, "").trim();
                const parsed = JSON.parse(text);
                result = {
                    ok: !!parsed.ok,
                    failed: Number(parsed.failed || 0),
                    error: parsed.error ? String(parsed.error) : undefined,
                    log: Array.isArray(parsed.log) ? parsed.log.map((x) => String(x)) : []
                };
            }
            catch {
                result = {
                    ok: false,
                    failed: 1,
                    error: String(res.stdErr || "Administrator permission was cancelled or the helper did not return a result."),
                    log: ["[FAIL] " + title]
                };
            }
        }
        finally {
            await removeQuiet(scriptFile);
            await removeQuiet(launcherFile);
            await removeQuiet(resultFile);
            await removeQuiet(logFile);
        }
        return result;
    }
    async function readRegistryBatch(items) {
        if (!items.length)
            return [];
        const rows = items.map((it, i) => "[pscustomobject]@{ i = " + i + "; path = " + psQuote(it.path) + "; name = " + psQuote(it.name) + " }").join(",\r\n");
        const script = [
            "$items = @(",
            rows,
            ")",
            "$out = @()",
            "foreach ($it in $items) {",
            "  if (-not (Test-Path -LiteralPath $it.path)) {",
            "    $out += [pscustomobject]@{ i = $it.i; existed = $false; value = $null; type = '' }",
            "    continue",
            "  }",
            "  try {",
            "    $key = Get-Item -LiteralPath $it.path -ErrorAction Stop",
            "    if ($key.GetValueNames() -contains $it.name) {",
            "      $v = $key.GetValue($it.name, $null, [Microsoft.Win32.RegistryValueOptions]::DoNotExpandEnvironmentNames)",
            "      $t = $key.GetValueKind($it.name).ToString()",
            "      $out += [pscustomobject]@{ i = $it.i; existed = $true; value = $v; type = $t }",
            "    } else {",
            "      $out += [pscustomobject]@{ i = $it.i; existed = $false; value = $null; type = '' }",
            "    }",
            "  } catch {",
            "    $out += [pscustomobject]@{ i = $it.i; error = $_.Exception.Message }",
            "  }",
            "}",
            "ConvertTo-Json -InputObject @($out) -Compress -Depth 6"
        ].join("\r\n");
        const res = await runPowerShell(script);
        const text = String(res.stdout || "").replace(/^\uFEFF/, "").trim();
        if (!text)
            throw new Error("Could not read registry values.");
        const parsed = JSON.parse(text);
        const list = Array.isArray(parsed) ? parsed : [parsed];
        for (const row of list) {
            if (row && row.error)
                throw new Error(String(row.error));
        }
        return list;
    }
    async function backupChanges(changes) {
        const seen = new Set();
        const need = [];
        for (const c of changes) {
            const key = c.path + "|" + c.name;
            if (backup.entries[key] || seen.has(key))
                continue;
            seen.add(key);
            need.push(c);
        }
        if (!need.length)
            return;
        const reads = await readRegistryBatch(need.map((c) => ({ path: c.path, name: c.name })));
        for (const row of reads) {
            const c = need[Number(row.i)];
            if (!c)
                continue;
            backup.entries[c.path + "|" + c.name] = {
                kind: "reg",
                path: c.path,
                name: c.name,
                existed: !!row.existed,
                value: row.existed ? row.value : null,
                type: String(row.type || "String")
            };
        }
    }
    async function loadBackup() {
        try {
            const text = String(await Neutralino.filesystem.readFile(backupPath())).replace(/^\uFEFF/, "");
            const parsed = JSON.parse(text);
            backup = {
                entries: parsed && typeof parsed.entries === "object" && parsed.entries ? parsed.entries : {},
                applied: parsed && Array.isArray(parsed.applied) ? parsed.applied.map((x) => String(x)) : []
            };
        }
        catch {
            backup = { entries: {}, applied: [] };
        }
    }
    async function saveBackup() {
        await Neutralino.filesystem.writeFile(backupPath(), JSON.stringify(backup, null, 2));
    }
    async function readLive() {
        try {
            const text = String(await Neutralino.filesystem.readFile(livePath())).replace(/^\uFEFF/, "");
            const parsed = JSON.parse(text);
            if (!parsed || typeof parsed !== "object")
                return null;
            return { previous: String(parsed.previous || ""), created: parsed.created ? String(parsed.created) : null };
        }
        catch {
            return null;
        }
    }
    async function writeLive(live) {
        await Neutralino.filesystem.writeFile(livePath(), JSON.stringify(live, null, 2));
    }
    function cleanCpu(value) {
        return String(value || "")
            .replace(/\(R\)|\(TM\)|CPU/gi, "")
            .replace(/\s+/g, " ")
            .trim();
    }
    async function init() {
        const base = String(await Neutralino.os.getPath("data"));
        dataDir = joinPath(base, "DSTweaks");
        tempDir = joinPath(String(await Neutralino.os.getPath("temp")), "DSTweaks");
        await ensureDir(dataDir);
        await ensureDir(tempDir);
        await loadBackup();
        try {
            sysInfo = await getSystemInfo(true);
        }
        catch {
            sysInfo = null;
        }
    }
    DS.init = init;
    function getTweaks() {
        return CATALOG.map((t) => ({
            ...t,
            presets: t.presets.slice()
        }));
    }
    DS.getTweaks = getTweaks;
    async function getStatus() {
        return {
            applied: backup.applied.slice(),
            entries: Object.keys(backup.entries).length
        };
    }
    DS.getStatus = getStatus;
    async function getSystemInfo(force) {
        if (sysInfo && !force)
            return sysInfo;
        const script = [
            "$ErrorActionPreference = 'SilentlyContinue'",
            "$cpu = (Get-CimInstance Win32_Processor | Select-Object -First 1).Name",
            "$gpu = (Get-CimInstance Win32_VideoController | ForEach-Object { $_.Name }) -join ' + '",
            "$ram = [math]::Round((Get-CimInstance Win32_ComputerSystem).TotalPhysicalMemory / 1GB)",
            "$os = (Get-CimInstance Win32_OperatingSystem).Caption",
            "$build = [Environment]::OSVersion.Version.Build",
            "$laptop = [bool](Get-CimInstance Win32_Battery -ErrorAction SilentlyContinue)",
            "@{ cpu = $cpu; gpu = $gpu; ram = $ram; os = $os; build = $build; laptop = $laptop } | ConvertTo-Json -Compress"
        ].join("\r\n");
        const res = await runPowerShell(script);
        const text = String(res.stdout || "").replace(/^\uFEFF/, "").trim();
        if (!text)
            throw new Error("Could not read system information.");
        const data = JSON.parse(text);
        const info = {
            cpu: cleanCpu(String(data.cpu || "Unknown CPU")),
            gpu: String(data.gpu || "Unknown GPU"),
            ram: Number(data.ram || 0),
            os: String(data.os || "Windows"),
            build: Number(data.build || 0),
            laptop: !!data.laptop
        };
        sysInfo = info;
        return info;
    }
    DS.getSystemInfo = getSystemInfo;
    async function getActivePowerPlan() {
        try {
            const res = await Neutralino.os.execCommand("powercfg /getactivescheme");
            const m = String(res.stdOut || "").match(/[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}/);
            return m ? m[0].toLowerCase() : "";
        }
        catch {
            return "";
        }
    }
    async function apply(ids) {
        try {
            const unique = Array.from(new Set(ids));
            const metas = unique
                .map((id) => CATALOG.find((t) => t.id === id))
                .filter((t) => !!t && !!DEFS[t.id]);
            if (!metas.length) {
                return { ok: false, failed: 0, error: "No valid tweaks selected.", log: [] };
            }
            const allChanges = [];
            for (const meta of metas) {
                const def = DEFS[meta.id];
                if (def.changes)
                    allChanges.push(...def.changes);
            }
            await backupChanges(allChanges);
            const steps = [];
            const powerTarget = joinPath(tempDir, "power-" + uid() + ".json");
            for (const meta of metas) {
                const def = DEFS[meta.id];
                if (def.changes) {
                    for (const change of def.changes) {
                        steps.push({ label: meta.title + ": " + change.name, command: regSetCommand(change) });
                    }
                }
                if (def.action === "power") {
                    const prev = await getActivePowerPlan();
                    if (prev && !backup.entries["power|scheme"]) {
                        backup.entries["power|scheme"] = { kind: "power", value: prev, created: null };
                    }
                    steps.push({ label: meta.title, command: powerPlanCommand(powerTarget) });
                }
                if (def.action === "dns") {
                    steps.push({ label: meta.title, command: "ipconfig /flushdns | Out-Null" });
                }
                if (def.action === "temp") {
                    steps.push({ label: meta.title, command: tempCommand() });
                }
            }
            await saveBackup();
            const result = await runElevated(steps, "Apply tweaks");
            const powerEntry = backup.entries["power|scheme"];
            if (powerEntry && powerEntry.kind === "power") {
                try {
                    const text = String(await Neutralino.filesystem.readFile(powerTarget)).replace(/^\uFEFF/, "").trim();
                    const info = JSON.parse(text);
                    if (info && info.target) {
                        powerEntry.created = info.created ? String(info.target) : null;
                    }
                }
                catch { }
            }
            await removeQuiet(powerTarget);
            const appliedSet = new Set(backup.applied);
            if (result.ok) {
                for (const meta of metas)
                    appliedSet.add(meta.id);
            }
            else {
                for (const meta of metas) {
                    const hasOk = result.log.some((line) => line.indexOf("[OK]") === 0 && line.indexOf(meta.title) >= 0);
                    const hasFail = result.log.some((line) => line.indexOf("[FAIL]") === 0 && line.indexOf(meta.title) >= 0);
                    if (hasOk && !hasFail)
                        appliedSet.add(meta.id);
                }
            }
            backup.applied = Array.from(appliedSet);
            await saveBackup();
            return result;
        }
        catch (e) {
            return { ok: false, failed: 1, error: String(e), log: ["[FAIL] " + String(e)] };
        }
    }
    DS.apply = apply;
    async function revertAll() {
        try {
            const steps = [];
            const live = await readLive();
            if (live) {
                if (live.previous) {
                    steps.push({ label: "End live mode: restore power plan", command: "powercfg /setactive " + psQuote(live.previous) });
                }
                if (live.created) {
                    steps.push({ label: "End live mode: delete plan", command: "powercfg /delete " + psQuote(live.created) });
                }
            }
            for (const key of Object.keys(backup.entries)) {
                const entry = backup.entries[key];
                if (entry.kind === "reg") {
                    steps.push({ label: "Restore " + entry.name, command: regRestoreCommand(entry) });
                }
                else if (entry.kind === "power") {
                    if (entry.value) {
                        steps.push({ label: "Restore previous power plan", command: "powercfg /setactive " + psQuote(entry.value) });
                    }
                    if (entry.created) {
                        steps.push({ label: "Delete DS Ultimate plan", command: "powercfg /delete " + psQuote(entry.created) });
                    }
                }
            }
            if (!steps.length) {
                if (live)
                    await removeQuiet(livePath());
                return { ok: true, failed: 0, log: ["Nothing to restore."] };
            }
            const result = await runElevated(steps, "Revert all");
            if (result.ok) {
                backup = { entries: {}, applied: [] };
                await saveBackup();
                await removeQuiet(livePath());
            }
            return result;
        }
        catch (e) {
            return { ok: false, failed: 1, error: String(e), log: ["[FAIL] " + String(e)] };
        }
    }
    DS.revertAll = revertAll;
    async function createRestorePoint() {
        return runElevated([
            {
                label: "Create restore point",
                command: "Checkpoint-Computer -Description 'DS Tweaks' -RestorePointType MODIFY_SETTINGS -ErrorAction Stop"
            }
        ], "Create restore point");
    }
    DS.createRestorePoint = createRestorePoint;
    const PROTECTED = new Set([
        "explorer", "powershell", "pwsh", "cmd", "conhost", "obs64", "obs32", "obs",
        "discord", "discordptb", "discordcanary", "fortniteclient-win64-shipping",
        "fortnitelauncher", "epicgameslauncher", "epicwebhelper", "dwm", "csrss",
        "winlogon", "applicationframehost", "textinputhost", "systemsettings",
        "shellexperiencehost", "startmenuexperiencehost", "searchhost", "searchapp",
        "lockapp", "taskmgr", "neutralino-win_x64", "ds-tweaks", "neutron"
    ]);
    async function listProcesses() {
        const script = [
            "$procs = Get-Process -ErrorAction SilentlyContinue | Where-Object { $_.MainWindowHandle -ne 0 -and $_.MainWindowTitle } | ForEach-Object {",
            "  [pscustomobject]@{ pid = [int]$_.Id; name = $_.ProcessName; title = $_.MainWindowTitle; memory = [math]::Round($_.WorkingSet64 / 1MB) }",
            "}",
            "ConvertTo-Json -InputObject @($procs) -Compress"
        ].join("\r\n");
        const res = await runPowerShell(script);
        const text = String(res.stdout || "").replace(/^\uFEFF/, "").trim();
        if (!text)
            return [];
        const parsed = JSON.parse(text);
        const arr = Array.isArray(parsed) ? parsed : [parsed];
        return arr
            .map((p) => ({
            pid: Number(p.pid || 0),
            name: String(p.name || ""),
            title: String(p.title || ""),
            memory: Number(p.memory || 0)
        }))
            .filter((p) => p.pid > 0 && p.name && !PROTECTED.has(p.name.toLowerCase()))
            .sort((a, b) => a.name.localeCompare(b.name));
    }
    DS.listProcesses = listProcesses;
    async function startLive(pids) {
        try {
            for (const pid of pids) {
                try {
                    await Neutralino.os.execCommand("taskkill /PID " + Number(pid));
                }
                catch { }
            }
            const prev = await getActivePowerPlan();
            const live = { previous: prev, created: null };
            await writeLive(live);
            const targetFile = joinPath(tempDir, "live-" + uid() + ".json");
            const result = await runElevated([
                { label: "Live mode: maximum performance", command: powerPlanCommand(targetFile) }
            ], "Live mode");
            try {
                const text = String(await Neutralino.filesystem.readFile(targetFile)).replace(/^\uFEFF/, "").trim();
                const info = JSON.parse(text);
                if (info && info.target) {
                    live.created = info.created ? String(info.target) : null;
                    await writeLive(live);
                }
            }
            catch { }
            await removeQuiet(targetFile);
            try {
                await Neutralino.os.execCommand("ipconfig /flushdns");
                result.log.push("[OK] DNS cache flushed");
            }
            catch {
                result.log.push("[FAIL] DNS cache flush");
            }
            return result;
        }
        catch (e) {
            return { ok: false, failed: 1, error: String(e), log: ["[FAIL] " + String(e)] };
        }
    }
    DS.startLive = startLive;
    async function endLive() {
        try {
            const live = await readLive();
            if (!live) {
                return { ok: true, failed: 0, log: ["Live mode was not active."] };
            }
            const steps = [];
            if (live.previous) {
                steps.push({ label: "Restore previous power plan", command: "powercfg /setactive " + psQuote(live.previous) });
            }
            if (live.created) {
                steps.push({ label: "Delete DS Ultimate plan", command: "powercfg /delete " + psQuote(live.created) });
            }
            if (!steps.length) {
                await removeQuiet(livePath());
                return { ok: true, failed: 0, log: ["Live mode ended."] };
            }
            const result = await runElevated(steps, "End live mode");
            if (result.ok)
                await removeQuiet(livePath());
            return result;
        }
        catch (e) {
            return { ok: false, failed: 1, error: String(e), log: ["[FAIL] " + String(e)] };
        }
    }
    DS.endLive = endLive;
    async function liveStatus() {
        const live = await readLive();
        return live ? { active: true, previous: live.previous } : { active: false };
    }
    DS.liveStatus = liveStatus;
    async function listStartup() {
        const script = [
            "$sources = @(",
            "  [pscustomobject]@{ root = 'HKCU:\\Software\\Microsoft\\Windows\\CurrentVersion\\Run'; approved = 'HKCU:\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run'; kind = 'reg'; scope = 'Current user' },",
            "  [pscustomobject]@{ root = 'HKLM:\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run'; approved = 'HKLM:\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run'; kind = 'reg'; scope = 'All users' },",
            "  [pscustomobject]@{ root = 'HKLM:\\SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Run'; approved = 'HKLM:\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run32'; kind = 'reg'; scope = 'All users' },",
            "  [pscustomobject]@{ root = [Environment]::GetFolderPath('Startup'); approved = 'HKCU:\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\StartupFolder'; kind = 'dir'; scope = 'Current user' },",
            "  [pscustomobject]@{ root = [Environment]::GetFolderPath('CommonStartup'); approved = 'HKLM:\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\StartupFolder'; kind = 'dir'; scope = 'All users' }",
            ")",
            "$out = @()",
            "foreach ($s in $sources) {",
            "  if ($s.kind -eq 'reg') {",
            "    if (Test-Path -LiteralPath $s.root) {",
            "      $key = Get-Item -LiteralPath $s.root",
            "      foreach ($name in $key.GetValueNames()) {",
            "        if ([string]::IsNullOrWhiteSpace($name)) { continue }",
            "        $enabled = $true",
            "        if (Test-Path -LiteralPath $s.approved) {",
            "          $a = Get-Item -LiteralPath $s.approved",
            "          if ($a.GetValueNames() -contains $name) {",
            "            $b = [byte[]]$a.GetValue($name)",
            "            if ($b.Length -gt 0 -and (($b[0] -band 1) -ne 0)) { $enabled = $false }",
            "          }",
            "        }",
            "        $out += [pscustomobject]@{ name = $name; scope = $s.scope; enabled = $enabled; approved = $s.approved }",
            "      }",
            "    }",
            "  } else {",
            "    if ($s.root -and (Test-Path -LiteralPath $s.root)) {",
            "      foreach ($file in Get-ChildItem -LiteralPath $s.root -File -ErrorAction SilentlyContinue) {",
            "        if ($file.Name -eq 'desktop.ini') { continue }",
            "        $name = $file.Name",
            "        $enabled = $true",
            "        if (Test-Path -LiteralPath $s.approved) {",
            "          $a = Get-Item -LiteralPath $s.approved",
            "          if ($a.GetValueNames() -contains $name) {",
            "            $b = [byte[]]$a.GetValue($name)",
            "            if ($b.Length -gt 0 -and (($b[0] -band 1) -ne 0)) { $enabled = $false }",
            "          }",
            "        }",
            "        $out += [pscustomobject]@{ name = $name; scope = $s.scope; enabled = $enabled; approved = $s.approved }",
            "      }",
            "    }",
            "  }",
            "}",
            "ConvertTo-Json -InputObject @($out) -Compress -Depth 5"
        ].join("\r\n");
        const res = await runPowerShell(script);
        const text = String(res.stdout || "").replace(/^\uFEFF/, "").trim();
        if (!text)
            return [];
        const parsed = JSON.parse(text);
        const arr = Array.isArray(parsed) ? parsed : [parsed];
        return arr
            .map((a) => ({
            name: String(a.name || ""),
            scope: String(a.scope || ""),
            enabled: !!a.enabled,
            approved: String(a.approved || "")
        }))
            .filter((a) => a.name)
            .sort((a, b) => a.name.localeCompare(b.name));
    }
    DS.listStartup = listStartup;
    async function saveStartup(changes) {
        try {
            const clean = changes.filter((c) => c && c.approved && c.name);
            if (!clean.length)
                return { ok: true, failed: 0, log: ["No startup changes."] };
            const regChanges = clean.map((c) => ({
                path: c.approved,
                name: c.name,
                type: "Binary",
                value: c.enabled
                    ? [2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0]
                    : [3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0]
            }));
            await backupChanges(regChanges);
            const steps = regChanges.map((c) => ({
                label: "Startup: " + c.name + " -> " + (c.value[0] === 2 ? "on" : "off"),
                command: regSetCommand(c)
            }));
            await saveBackup();
            const result = await runElevated(steps, "Startup apps");
            await saveBackup();
            return result;
        }
        catch (e) {
            return { ok: false, failed: 1, error: String(e), log: ["[FAIL] " + String(e)] };
        }
    }
    DS.saveStartup = saveStartup;
    async function findFortnite() {
        const script = [
            "$manifestDir = Join-Path $env:ProgramData 'Epic\\EpicGamesLauncher\\Data\\Manifests'",
            "$found = ''",
            "if (Test-Path -LiteralPath $manifestDir) {",
            "  foreach ($f in Get-ChildItem -LiteralPath $manifestDir -Filter '*.item' -ErrorAction SilentlyContinue) {",
            "    try {",
            "      $j = Get-Content -LiteralPath $f.FullName -Raw | ConvertFrom-Json",
            "      if ($j.DisplayName -eq 'Fortnite' -and $j.InstallLocation) {",
            "        $exe = Join-Path $j.InstallLocation 'FortniteGame\\Binaries\\Win64\\FortniteClient-Win64-Shipping.exe'",
            "        if (Test-Path -LiteralPath $exe) { $found = $exe; break }",
            "      }",
            "    } catch {}",
            "  }",
            "}",
            "if (-not $found) {",
            "  $fb = 'C:\\Program Files\\Epic Games\\Fortnite\\FortniteGame\\Binaries\\Win64\\FortniteClient-Win64-Shipping.exe'",
            "  if (Test-Path -LiteralPath $fb) { $found = $fb }",
            "}",
            "Write-Output $found"
        ].join("\r\n");
        const res = await runPowerShell(script);
        return String(res.stdout || "").replace(/^\uFEFF/, "").trim();
    }
    DS.findFortnite = findFortnite;
    async function applyFortnite(settings, knownExe) {
        try {
            const exe = knownExe || (await findFortnite());
            const changes = [];
            if (settings.priority) {
                changes.push({
                    path: "HKLM:\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options\\FortniteClient-Win64-Shipping.exe\\PerfOptions",
                    name: "CpuPriorityClass",
                    type: "DWord",
                    value: 3
                });
            }
            if (settings.gpu && exe) {
                changes.push({
                    path: "HKCU:\\Software\\Microsoft\\DirectX\\UserGpuPreferences",
                    name: exe,
                    type: "String",
                    value: "GpuPreference=2;"
                });
            }
            if (settings.gameMode) {
                changes.push({ path: "HKCU:\\Software\\Microsoft\\GameBar", name: "AutoGameModeEnabled", type: "DWord", value: 1 }, { path: "HKCU:\\System\\GameConfigStore", name: "GameDVR_Enabled", type: "DWord", value: 0 }, { path: "HKCU:\\Software\\Microsoft\\Windows\\CurrentVersion\\GameDVR", name: "AppCaptureEnabled", type: "DWord", value: 0 });
            }
            if (!changes.length) {
                return { ok: true, failed: 0, log: ["Nothing selected."] };
            }
            await backupChanges(changes);
            const steps = changes.map((c) => ({
                label: "Fortnite: " + c.name,
                command: regSetCommand(c)
            }));
            await saveBackup();
            const result = await runElevated(steps, "Fortnite profile");
            if (settings.gpu && !exe) {
                result.log.push("[INFO] Fortnite was not found; GPU preference was skipped.");
            }
            await saveBackup();
            return result;
        }
        catch (e) {
            return { ok: false, failed: 1, error: String(e), log: ["[FAIL] " + String(e)] };
        }
    }
    DS.applyFortnite = applyFortnite;
    async function checkUpdates(repo) {
        try {
            if (!/^[A-Za-z0-9_.-]+\/[A-Za-z0-9_.-]+$/.test(repo)) {
                return { ok: false, error: "Invalid GitHub repository name." };
            }
            const url = "https://api.github.com/repos/" + repo + "/releases/latest";
            const script = [
                "$ErrorActionPreference = 'Stop'",
                "$headers = @{ 'User-Agent' = 'DS-Tweaks-App'; 'Accept' = 'application/vnd.github+json' }",
                "try {",
                "  $r = Invoke-RestMethod -Uri " + psQuote(url) + " -Headers $headers -TimeoutSec 25",
                "  $asset = @($r.assets) | Where-Object { $_.name -match '\\.(exe|zip|msi)$' } | Select-Object -First 1",
                "  @{ ok = $true; tag = $r.tag_name; name = $r.name; url = $r.html_url; body = $r.body; published = $r.published_at; assetUrl = $(if ($asset) { $asset.browser_download_url } else { '' }); assetName = $(if ($asset) { $asset.name } else { '' }) } | ConvertTo-Json -Compress -Depth 5",
                "} catch {",
                "  @{ ok = $false; error = $_.Exception.Message } | ConvertTo-Json -Compress",
                "}"
            ].join("\r\n");
            const res = await runPowerShell(script);
            const text = String(res.stdout || "").replace(/^\uFEFF/, "").trim();
            if (!text)
                return { ok: false, error: "GitHub did not return a response." };
            const data = JSON.parse(text);
            if (!data.ok)
                return { ok: false, error: String(data.error || "GitHub check failed.") };
            return {
                ok: true,
                update: {
                    tag: String(data.tag || ""),
                    name: String(data.name || ""),
                    url: String(data.url || ""),
                    body: String(data.body || ""),
                    published: String(data.published || ""),
                    assetUrl: String(data.assetUrl || ""),
                    assetName: String(data.assetName || "")
                }
            };
        }
        catch (e) {
            return { ok: false, error: String(e) };
        }
    }
    DS.checkUpdates = checkUpdates;
    async function downloadUpdate(url, name) {
        if (!/^https:\/\/(github\.com|objects\.githubusercontent\.com)\//.test(url)) {
            throw new Error("Unexpected update URL.");
        }
        const safeName = String(name || "DS-Tweaks-update.exe").replace(/[^A-Za-z0-9._-]/g, "_");
        if (!/\.(exe|zip|msi)$/i.test(safeName)) {
            throw new Error("Unexpected update file type.");
        }
        const downloads = String(await Neutralino.os.getPath("downloads"));
        const out = joinPath(downloads, safeName);
        const script = [
            "$ErrorActionPreference = 'Stop'",
            "$ProgressPreference = 'SilentlyContinue'",
            "[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12",
            "Invoke-WebRequest -Uri " + psQuote(url) + " -OutFile " + psQuote(out) + " -UseBasicParsing -TimeoutSec 300",
            "Write-Output " + psQuote(out)
        ].join("\r\n");
        const res = await runPowerShell(script);
        if (res.exitCode !== 0) {
            throw new Error(String(res.stderr || "Download failed.").trim());
        }
        try {
            await Neutralino.os.execCommand('explorer.exe /select,"' + out + '"');
        }
        catch { }
        return out;
    }
    DS.downloadUpdate = downloadUpdate;
    async function openLink(url) {
        await Neutralino.os.open(url);
    }
    DS.openLink = openLink;
})(DS || (DS = {}));
