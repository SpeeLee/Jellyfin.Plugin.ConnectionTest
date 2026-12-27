const { test } = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const vm = require('node:vm');
const path = require('node:path');

function setup(responses) {
    const elements = {};
    for (const id of ['ctRun', 'ctOut', 'ctApply', 'ctNote']) {
        elements[id] = {
            style: {},
            addEventListener(_type, handler) { this.handler = handler; }
        };
    }
    const page = { querySelector(selector) { return elements[selector.slice(1)]; } };
    let time = 0;
    const html = fs.readFileSync(path.join(__dirname, '../Web/connectiontest.html'), 'utf8');
    const script = html.match(/<script>([\s\S]*?)<\/script>/)[1];
    vm.runInNewContext(script, {
        document: { querySelector: () => page },
        ApiClient: { getUrl: (p) => p, accessToken: () => 'token' },
        performance: { now: () => time += 1000 },
        fetch: async () => {
            if (!responses.length) throw new Error('Unexpected request');
            return responses.shift();
        },
        Uint8Array
    });
    return elements;
}

function response(data, status = 200) {
    return {
        ok: status >= 200 && status < 300,
        status,
        arrayBuffer: async () => ({ byteLength: 8 * 1024 * 1024 }),
        json: async () => data
    };
}

test('displays the returned preset and applies it only after a successful test', async () => {
    const elements = setup([
        response(), response(), response({ bitrate: 40000000, referenceHeight: 2160 }),
        response()
    ]);
    await elements.ctRun.handler.call(elements.ctRun);
    assert.match(elements.ctOut.textContent, /Recommended Jellyfin Web quality: 40 Mbps/);
    assert.match(elements.ctOut.textContent, /Preset reference height: 2160p/);
    assert.equal(elements.ctApply.style.display, '');
    await elements.ctApply.handler.call(elements.ctApply);
    assert.match(elements.ctNote.textContent, /limit applied/);
});

test('rejects failed or malformed recommendations and hides stale apply button', async () => {
    const elements = setup([
        response(), response(), response({ bitrate: 40000000, referenceHeight: 2160 }),
        response(), response(), response({ error: 'failed' })
    ]);
    await elements.ctRun.handler.call(elements.ctRun);
    await elements.ctRun.handler.call(elements.ctRun);
    assert.match(elements.ctOut.textContent, /invalid recommendation/);
    assert.equal(elements.ctApply.style.display, 'none');
});

test('surfaces HTTP failures instead of displaying undefined', async () => {
    const elements = setup([response(), response(), response(null, 401)]);
    await elements.ctRun.handler.call(elements.ctRun);
    assert.match(elements.ctOut.textContent, /Request failed \(401\)/);
    assert.equal(elements.ctApply.style.display, 'none');
});

test('reports speeds below the lowest preset', async () => {
    const elements = setup([response(), response(), response(null, 422)]);
    await elements.ctRun.handler.call(elements.ctRun);
    assert.match(elements.ctOut.textContent, /too slow/);
    assert.equal(elements.ctApply.style.display, 'none');
});
