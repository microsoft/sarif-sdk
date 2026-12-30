'use strict'

const assert = require('node:assert/strict')
const { spawnSync } = require('node:child_process')
const fs = require('node:fs')
const os = require('node:os')
const path = require('node:path')
const { test } = require('node:test')

const npmRoot = path.join(__dirname, '..', '..', 'npm')
const packages = ['sarif-multitool', 'sarif-multitool-linux', 'sarif-multitool-darwin', 'sarif-multitool-win32']

const stubSource = `if (process.env.SARIF_STUB_SIGNAL) process.kill(process.pid, 'SIGKILL')
process.stdout.write(JSON.stringify(process.argv.slice(2)))
process.exitCode = Number(process.env.SARIF_STUB_EXIT || 0)
`

function setUpLauncher(packageName, executable) {
	const dir = fs.mkdtempSync(path.join(os.tmpdir(), 'sarif multitool '))
	fs.copyFileSync(path.join(npmRoot, packageName, 'bin.js'), path.join(dir, 'bin.js'))
	fs.writeFileSync(path.join(dir, 'index.js'), `module.exports = ${JSON.stringify(executable)}\n`)
	fs.writeFileSync(path.join(dir, 'stub.js'), stubSource)
	return dir
}

function runLauncher(dir, args, env) {
	return spawnSync(process.execPath, [path.join(dir, 'bin.js'), ...args], {
		encoding: 'utf8',
		env: { ...process.env, ...env },
	})
}

for (const packageName of packages) {
	test(`${packageName} passes arguments verbatim`, () => {
		const dir = setUpLauncher(packageName, process.execPath)
		try {
			const args = ['$(echo changed)', 'a;b', 'a&b', 'a|b', '`echo changed`', '%PATH%', 'with space', '', 'last']
			const result = runLauncher(dir, [path.join(dir, 'stub.js'), ...args])
			assert.equal(result.status, 0, result.stderr)
			assert.deepEqual(JSON.parse(result.stdout), args)
		} finally {
			fs.rmSync(dir, { recursive: true, force: true })
		}
	})

	test(`${packageName} propagates the exit code`, () => {
		const dir = setUpLauncher(packageName, process.execPath)
		try {
			const result = runLauncher(dir, [path.join(dir, 'stub.js')], { SARIF_STUB_EXIT: '3' })
			assert.equal(result.status, 3, result.stderr)
		} finally {
			fs.rmSync(dir, { recursive: true, force: true })
		}
	})

	// On Windows a killed child reports exit code 1, not a null status.
	test(`${packageName} fails when the child is killed by a signal`, { skip: process.platform === 'win32' }, () => {
		const dir = setUpLauncher(packageName, process.execPath)
		try {
			const result = runLauncher(dir, [path.join(dir, 'stub.js')], { SARIF_STUB_SIGNAL: '1' })
			assert.equal(result.status, 1, result.stderr)
		} finally {
			fs.rmSync(dir, { recursive: true, force: true })
		}
	})

	test(`${packageName} fails when the executable is missing`, () => {
		const dir = setUpLauncher(packageName, path.join(os.tmpdir(), 'sarif-multitool-missing', 'Sarif.Multitool'))
		try {
			const result = runLauncher(dir, [])
			assert.notEqual(result.status, 0)
			assert.notEqual(result.stderr.trim(), '')
		} finally {
			fs.rmSync(dir, { recursive: true, force: true })
		}
	})
}
