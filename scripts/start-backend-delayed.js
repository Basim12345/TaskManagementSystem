const { spawn } = require('child_process');
const path = require('path');

const delayMs = Number(process.env.BACKEND_DELAY_MS || 4000);
const root = path.resolve(__dirname, '..');

setTimeout(() => {
    const child = spawn(
        'dotnet',
        [
            'run',
            '--project',
            'TaskManagement.API/TaskManagement.API.csproj',
            '--launch-profile',
            'http'
        ],
        { cwd: root, stdio: 'inherit', shell: true }
    );

    child.on('exit', (code) => process.exit(code ?? 0));
}, delayMs);
