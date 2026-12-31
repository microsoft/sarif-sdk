// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

/**
 * Unit coverage for `rebaseRun` leak detection on uriBaseId chains.
 *
 * Runs against the built dist/. Run via `npm run test:unit`.
 */

import { test } from 'node:test';
import assert from 'node:assert/strict';
import { rebaseRun } from '../dist/rebase.js';

const SHA = '0123456789abcdef0123456789abcdef01234567';

function runWith(bases, location, vcpBaseId) {
  const run = {
    tool: { driver: { name: 't' } },
    originalUriBaseIds: bases,
    results: [
      {
        ruleId: 'NOVEL-x',
        message: { text: 'x' },
        locations: [{ physicalLocation: { artifactLocation: location } }],
      },
    ],
  };
  if (vcpBaseId) {
    run.versionControlProvenance = [
      {
        repositoryUri: 'https://github.com/microsoft/sarif-sdk',
        revisionId: SHA,
        mappedTo: { uriBaseId: vcpBaseId },
      },
    ];
  }
  return run;
}

test('no-repo rejects a relative base definition that climbs above its parent', () => {
  const run = runWith(
    { ROOT: { uri: 'file:///scan/root/' }, SRC: { uri: '../sibling/', uriBaseId: 'ROOT' } },
    { uri: 'a.ts', uriBaseId: 'SRC' },
  );
  const result = rebaseRun(run, true);
  assert.equal(result.success, false);
  assert.ok(result.errors.some((e) => e.includes('../sibling/')));
});

test('no-repo rejects a climb hidden by a tab that URL parsing drops', () => {
  const run = runWith({ ROOT: { uri: 'file:///scan/root/' } }, { uri: '.\t./sibling.ts', uriBaseId: 'ROOT' });
  assert.equal(rebaseRun(run, true).success, false);
});

test('no-repo rejects a climb hidden by a trailing space that URL parsing trims', () => {
  const run = runWith({ ROOT: { uri: 'file:///scan/root/' } }, { uri: '.. ', uriBaseId: 'ROOT' });
  assert.equal(rebaseRun(run, true).success, false);
});

test('no-repo accepts a leading space, which stays part of the path under its base', () => {
  const run = runWith({ ROOT: { uri: 'file:///scan/root/' } }, { uri: ' ../inside.ts', uriBaseId: 'ROOT' });
  assert.equal(rebaseRun(run, true).success, true);
});

test('repo mode rejects an unresolved based reference whose base id matches a minted id', () => {
  const run = runWith(
    { ROOT: { uri: 'file:///src/sarif-sdk/' }, SRCROOT: { uri: '../sibling/', uriBaseId: 'ROOT' } },
    { uri: 'a.ts', uriBaseId: 'SRCROOT' },
    'ROOT',
  );
  const result = rebaseRun(run);
  assert.equal(result.success, false);
  assert.ok(result.errors.some((e) => e.includes("'a.ts'")));
});
