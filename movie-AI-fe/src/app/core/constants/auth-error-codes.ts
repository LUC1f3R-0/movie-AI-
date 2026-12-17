export const AuthErrorCodes = {
  AccessTokenMissing: 'ACCESS_TOKEN_MISSING',
  AccessTokenExpired: 'ACCESS_TOKEN_EXPIRED',
  AccessTokenInvalid: 'ACCESS_TOKEN_INVALID',

  RefreshTokenMissing: 'REFRESH_TOKEN_MISSING',
  RefreshTokenInvalid: 'REFRESH_TOKEN_INVALID',
  RefreshTokenExpired: 'REFRESH_TOKEN_EXPIRED',

  InvalidCredentials: 'INVALID_CREDENTIALS'
} as const;