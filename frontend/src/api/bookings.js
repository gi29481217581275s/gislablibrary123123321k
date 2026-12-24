import { mockGetBookings, mockCreateBooking } from './mockBookings.js'
import { getToken } from './auth.js'

const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'
const USE_MOCK = import.meta.env.VITE_USE_MOCK !== 'false'

function makeHttpError(status, message) {
  const err = new Error(message || `HTTP ${status}`)
  err.kind = 'http'
  err.status = status
  return err
}

function makeNetworkError(cause) {
  const err = new Error('Нет связи с сервером')
  err.kind = 'network'
  err.status = 0
  err.cause = cause
  return err
}

function authHeaders() {
  const token = getToken()
  return token ? { Authorization: `Bearer ${token}` } : {}
}

async function request(path, options = {}) {
  const url = `${baseUrl}${path}`
  let response

  try {
    response = await fetch(url, {
      ...options,
      headers: {
        ...(options.headers || {}),
        ...authHeaders()
      }
    })
  } catch (err) {
    console.error('FETCH FAILED:', url, err)
    throw makeNetworkError(err)
  }

  if (!response.ok) {
    let data = null
    try {
      data = await response.json()
    } catch {
      // ignore
    }
    throw makeHttpError(response.status, data?.error || `HTTP ${response.status}`)
  }

  return response.json()
}

export async function getBookings() {
  if (USE_MOCK) {
    const res = await mockGetBookings()
    if (!res.ok) throw makeHttpError(res.status, res.data?.error)
    return res.data
  }
  return request('/api/bookings')
}

export async function createBooking(body) {
  if (USE_MOCK) {
    const res = await mockCreateBooking(body)
    if (!res.ok) throw makeHttpError(res.status, res.data?.error)
    return res.data
  }
  return request('/api/bookings', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body)
  })
}

export async function assignBooking(id, assigneeUserId) {
  return request(`/api/bookings/${id}/assignee`, {
    method: 'PATCH',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ assigneeUserId })
  })
}

export async function changeBookingStatus(id, status) {
  return request(`/api/bookings/${id}/status`, {
    method: 'PATCH',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ status })
  })
}