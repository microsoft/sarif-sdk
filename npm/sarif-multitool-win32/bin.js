#!/usr/bin/env node
const { status, error } = require('child_process').spawnSync(
	require('./'),
	process.argv.slice(2),
	{ stdio: 'inherit' }
)
if (error) {
	console.error(error.message)
	process.exitCode = 1
} else {
	process.exitCode = status === null ? 1 : status
}
