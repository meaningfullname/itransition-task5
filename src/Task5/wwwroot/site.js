dayjs.extend(dayjs_plugin_relativeTime)

for (const time of document.querySelectorAll('time')) {
  const at = dayjs(time.dateTime)
  time.textContent = at.fromNow()
  time.dataset.tip = at.format('MMMM D, YYYY HH:mm:ss')
}

const selectAll = document.getElementById('selectAll')
const boxes = [...document.querySelectorAll('input[name="ids"]')]
const buttons = document.querySelectorAll('[data-needs-selection]')

function refresh() {
  const count = boxes.filter(box => box.checked).length
  selectAll.checked = count > 0 && count === boxes.length
  selectAll.indeterminate = count > 0 && count < boxes.length
  buttons.forEach(button => button.disabled = count === 0)
}

selectAll?.addEventListener('change', () => {
  boxes.forEach(box => box.checked = selectAll.checked)
  refresh()
})
boxes.forEach(box => box.addEventListener('change', refresh))
