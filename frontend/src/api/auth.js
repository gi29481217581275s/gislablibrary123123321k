const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

export async function login(loginValue, password) {
  const response = await fetch(`${baseUrl}/api/auth/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ login: loginValue, password })
  })

  let data = null
  try {
    data = await response.json()
  } catch {
    // ignore
  }

  if (!response.ok) {
    const err = new Error(data?.error || `HTTP ${response.status}`)
    err.status = response.status
    throw err
  }

  return data
}

export function saveAuth(data) {
  localStorage.setItem('auth_token', data.token)
  localStorage.setItem('auth_user', JSON.stringify(data.user))
}

export function getToken() {
  return localStorage.getItem('auth_token')
}

export function getAuthUser() {
  const raw = localStorage.getItem('auth_user')
  if (!raw) return null
  try {
    return JSON.parse(raw)
  } catch {
    return null
  }
}

export function clearAuth() {
  localStorage.removeItem('auth_token')
  localStorage.removeItem('auth_user')
}