const { execSync } = require('child_process');

const port = Number(process.argv[2] || 3000);

function getPidsOnPortWindows(p) {
    try {
        const out = execSync(`netstat -ano -p tcp`, { stdio: ['pipe', 'pipe', 'ignore'] }).toString();
        const pids = new Set();
        for (const line of out.split('\n')) {
            const cols = line.trim().split(/\s+/);
            if (cols.length >= 5 && cols[1] === `0.0.0.0:${p}` && cols[3] === 'LISTENING') {
                pids.add(cols[4]);
            }
        }
        return [...pids];
    } catch {
        return [];
    }
}

function getPidsOnPortUnix(p) {
    try {
        const out = execSync(`lsof -ti tcp:${p} -sTCP:LISTEN`, { stdio: ['pipe', 'pipe', 'ignore'] }).toString();
        return [...new Set(out.split('\n').map(s => s.trim()).filter(Boolean))];
    } catch {
        return [];
    }
}

const isWindows = process.platform === 'win32';
const pids = isWindows ? getPidsOnPortWindows(port) : getPidsOnPortUnix(port);

if (pids.length === 0) {
    console.log(`[free-port] Port ${port} is free.`);
    process.exit(0);
}

for (const pid of pids) {
    try {
        if (isWindows) {
            execSync(`taskkill /PID ${pid} /T /F`, { stdio: 'ignore' });
        } else {
            execSync(`kill -9 ${pid}`, { stdio: 'ignore' });
        }
        console.log(`[free-port] Killed stale process ${pid} holding port ${port}.`);
    } catch (err) {
        console.warn(`[free-port] Could not kill PID ${pid}: ${err.message}`);
    }
}

setTimeout(() => process.exit(0), 500);
