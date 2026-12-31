(function () {
  'use strict';

  const root = document.getElementById('qs-buy');
  if (!root || root.dataset.ready) return;

  const get = name => root.querySelector('#qb-' + name);
  const cost = get('cost');
  const supplier = get('supplier');
  const note = get('note');
  const id = get('id');
  const checks = ['stop', 'pass', 'open', 'low'];
  const formatter = new Intl.NumberFormat('en-IE', { style: 'currency', currency: 'EUR' });
  let count = 0;

  function message(text, kind) {
    note.dataset.kind = kind || '';
    note.textContent = text;
    [cost, supplier].forEach(field => {
      field.removeAttribute('aria-invalid');
      field.removeAttribute('aria-describedby');
    });
  }

  function error(field, text) {
    message(text, 'stop');
    field.setAttribute('aria-invalid', 'true');
    field.setAttribute('aria-describedby', note.id);
  }

  function progress(name) {
    if (name) get(name).setAttribute('data-done', '');
    const completed = checks.filter(key => get(key).hasAttribute('data-done')).length;
    get('progress').textContent = completed + ' of 4 checks complete' +
      (completed === 4 ? '. Ready to build this in Designer.' : '');
  }

  function closeRecord() {
    id.setAttribute('aria-expanded', 'false');
    get('record').hidden = true;
  }

  function setExample(amount) {
    cost.value = amount;
    supplier.value = '';
    closeRecord();
    message('Supplier is blank. Select Submit to check this amount.');
  }

  function reset() {
    setExample('1000');
    count = 0;
    checks.forEach(key => get(key).removeAttribute('data-done'));
    progress();
    get('row').hidden = true;
    get('empty').hidden = false;
    ['id', 'total', 'reference', 'details'].forEach(key => { get(key).textContent = ''; });
    message('Leave Supplier blank and select Submit. What do you expect?');
  }

  function submit() {
    const input = cost.value.trim();
    if (!/^\d{1,9}([.,]\d{1,2})?$/.test(input)) {
      error(cost, 'Enter a cost without thousands separators, for example 1000 or 999.99.');
      return;
    }
    const parts = input.split(/[.,]/);
    const cents = Number(parts[0]) * 100 + Number((parts[1] || '').padEnd(2, '0'));
    const atLimit = cents >= 100000;
    const vendor = supplier.value;
    if (atLimit && !vendor) {
      progress('stop');
      error(supplier, 'Submission stopped. Select a supplier for purchases of €1,000 or more. Choose Birch Audio and submit again.');
      return;
    }

    if (atLimit) progress('pass');
    if (!atLimit && !vendor) progress('low');
    const total = formatter.format(cents / 100);
    const number = 'PR-' + String(++count).padStart(3, '0');
    id.textContent = number;
    get('total').textContent = total;
    get('reference').textContent = number + ' · Conference microphones';
    get('details').textContent = total + ' · ' + (vendor || 'No supplier selected') + ' · Completed';
    closeRecord();
    get('empty').hidden = true;
    get('row').hidden = false;
    const why = atLimit ? 'The supplier check passed.' : 'Below €1,000, a supplier is optional.';
    message(why + ' Open ' + number + ' in the practice register to see the completed request.', 'pass');
  }

  id.addEventListener('click', () => {
    if (!get('record').hidden) {
      closeRecord();
      message('Record closed. Each successful submission creates a new example ID.');
      return;
    }
    id.setAttribute('aria-expanded', 'true');
    get('record').hidden = false;
    progress('open');
    message('Opened ' + id.textContent + '. ' + get('details').textContent + '. ' +
      get('progress').textContent, 'pass');
  });

  function edited() {
    message('Select Submit to test the new values. The register keeps the last successful submission.');
  }

  cost.addEventListener('input', edited);
  cost.addEventListener('keydown', event => {
    if (event.key === 'Enter' && !event.isComposing && !event.repeat) {
      event.preventDefault();
      submit();
    }
  });
  supplier.addEventListener('change', edited);
  get('below').addEventListener('click', () => setExample('999.99'));
  get('boundary').addEventListener('click', () => setExample('1000'));
  get('submit').addEventListener('click', submit);
  get('reset').addEventListener('click', reset);

  reset();
  get('fallback').hidden = true;
  ['reset', 'exercise', 'tail'].forEach(key => { get(key).hidden = false; });
  root.dataset.ready = 'true';
})();
