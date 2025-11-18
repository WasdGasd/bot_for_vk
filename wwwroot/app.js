const api = {
  logs: '/api/logs',
  commands: '/api/commands',
  stats: '/api/stats'
};

function $(sel){ return document.querySelector(sel) }
function $all(sel){ return Array.from(document.querySelectorAll(sel)) }

document.addEventListener('DOMContentLoaded', () => {
  $all('nav button').forEach(btn=>{
    btn.addEventListener('click', e=>{
      $all('nav button').forEach(b=>b.classList.remove('active'));
      btn.classList.add('active');
      showView(btn.dataset.view);
    });
  });

  $('#refresh-logs').addEventListener('click', loadLogs);
  $('#refresh-stats').addEventListener('click', loadStats);

  const form = $('#command-form');
  form.addEventListener('submit', async (e)=>{
    e.preventDefault();
    const id = $('#cmd-id').value;
    const trigger = $('#cmd-trigger').value.trim();
    const response = $('#cmd-response').value.trim();
    if(!trigger || !response) return alert('Заполните поля');

    const payload = { id: id ? parseInt(id): 0, Trigger: trigger, Response: response };
    const method = id ? 'PUT' : 'POST';
    const url = api.commands;
    const res = await fetch(url, {
      method, headers:{'Content-Type':'application/json'}, body: JSON.stringify(payload)
    });
    if(res.ok){ resetCommandForm(); loadCommands() } else {
      alert('Ошибка при сохранении команды');
    }
  });

  $('#cmd-reset').addEventListener('click', resetCommandForm);

  loadLogs();
  loadCommands();
  loadStats();
});

function showView(name){
  $all('.view').forEach(v=>{
    v.classList.toggle('hidden', !v.id.endsWith(name));
  });
}

async function loadLogs(){
  const el = $('#logs-container');
  el.innerHTML = 'Загрузка...';
  try{
    const r = await fetch(api.logs);
    const data = await r.json();
    if(!Array.isArray(data)) { el.innerText = JSON.stringify(data); return; }
    el.innerHTML = data.map(l => `<div class="log-entry"><strong>${escapeHtml(l.level ?? '')}</strong> — ${escapeHtml(l.message ?? '')} <div style="font-size:12px;color:#666">${escapeHtml(l.timestamp ?? '')}</div></div>`).join('');
  }catch(err){
    el.innerText = 'Ошибка загрузки логов: '+err.message;
  }
}

async function loadCommands(){
  const el = $('#commands-container');
  el.innerHTML = 'Загрузка...';
  try{
    const r = await fetch(api.commands);
    const data = await r.json();
    if(!Array.isArray(data)) { el.innerText = JSON.stringify(data); return; }

    el.innerHTML = data.map(cmd=>{
      return `<div class="command-row">
        <div><strong>${escapeHtml(cmd.trigger ?? cmd.Trigger ?? '')}</strong><div style="font-size:12px;color:#666">${escapeHtml(cmd.response ?? cmd.Response ?? '')}</div></div>
        <div class="command-actions">
          <button data-id="${cmd.id ?? cmd.Id}" data-action="edit">Редактировать</button>
          <button data-id="${cmd.id ?? cmd.Id}" data-action="delete">Удалить</button>
        </div>
      </div>`
    }).join('');

    el.querySelectorAll('button[data-action]').forEach(btn=>{
      btn.addEventListener('click', async (e)=>{
        const id = btn.dataset.id;
        if(btn.dataset.action === 'edit'){
          const item = data.find(d => (d.id ?? d.Id).toString() === id);
          if(item){
            $('#cmd-id').value = item.id ?? item.Id ?? '';
            $('#cmd-trigger').value = item.trigger ?? item.Trigger ?? '';
            $('#cmd-response').value = item.response ?? item.Response ?? '';
          }
        } else if(btn.dataset.action === 'delete'){
          if(!confirm('Удалить команду?')) return;
          const res = await fetch(api.commands + '/' + id, { method: 'DELETE' });
          if(res.ok) loadCommands(); else alert('Ошибка удаления');
        }
      });
    });

  }catch(err){
    el.innerText = 'Ошибка загрузки команд: '+err.message;
  }
}

function resetCommandForm(){
  $('#cmd-id').value = '';
  $('#cmd-trigger').value = '';
  $('#cmd-response').value = '';
}

async function loadStats(){
  const el = $('#stats-container');
  el.innerHTML = 'Загрузка...';
  try{
    const r = await fetch(api.stats);
    const data = await r.json();
    el.innerHTML = `<pre>${escapeHtml(JSON.stringify(data, null, 2))}</pre>`;
  }catch(err){
    el.innerText = 'Ошибка загрузки статистики: '+err.message;
  }
}

function escapeHtml(s){
  if(s==null) return '';
  return String(s).replace(/[&<>"']/g, m => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":"&#39;"}[m]));
}
