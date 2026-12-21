const DELAY_MS = 500

function delay(ms) {
  return new Promise((resolve) => setTimeout(resolve, ms))
}

let nextId = 3

let mockItems = [
  { id: 1, number: 'BR-0001', title: 'Бронь на среду', resourceId: 12, description: 'Нужна книга по алгоритмам на один день', status: 'New', assigneeUserId: null },
  { id: 2, number: 'BR-0002', title: 'Учебник по алгоритмам', resourceId: 7, description: 'Рабочее место у окна на пару часов', status: 'InProgress', assigneeUserId: 2 }
]

function makeNumber(id) {
  return `BR-${String(id).padStart(4, '0')}`
}

function isMockEmpty() {
  return typeof sessionStorage !== 'undefined' && sessionStorage.getItem('mock_empty') === '1'
}

function isMockListError() {
  return typeof sessionStorage !== 'undefined' && sessionStorage.getItem('mock_list_error') === '1'
}

export async function mockGetBookings() {
  await delay(DELAY_MS)

  if (isMockListError()) {
    return { ok: false, status: 500, data: { error: 'Mock server error' } }
  }

  if (isMockEmpty()) {
    return { ok: true, status: 200, data: [] }
  }

  return { ok: true, status: 200, data: [...mockItems] }
}

export async function mockCreateBooking(body) {
  await delay(DELAY_MS)

  const title = (body?.title ?? '').trim()
  const description = (body?.description ?? '').trim()
  const resourceId = body?.resourceId

  if (title.length < 5 || title.length > 80 || title.includes('force400')) {
    return { ok: false, status: 400, data: { error: 'Проверьте поля' } }
  }

  if (!Number.isInteger(resourceId) || resourceId <= 0) {
    return { ok: false, status: 400, data: { error: 'Проверьте поля' } }
  }

  if (description.length < 10 || description.length > 500) {
    return { ok: false, status: 400, data: { error: 'Проверьте поля' } }
  }

  if (title.includes('force500')) {
    return { ok: false, status: 500, data: { error: 'Internal server error' } }
  }

  const id = nextId++
  const created = {
    id,
    number: makeNumber(id),
    title,
    resourceId,
    description,
    status: 'New',
    createdByUserId: 1,
    assigneeUserId: null
  }

  mockItems.push(created)

  return { ok: true, status: 201, data: created }
}