export const AuthErrorCodes = {
  AccessTokenMissing: 'ACCESS_TOKEN_MISSING',
  AccessTokenExpired: 'ACCESS_TOKEN_EXPIRED',

  RefreshTokenMissing: 'REFRESH_TOKEN_MISSING',
  RefreshTokenExpired: 'REFRESH_TOKEN_EXPIRED',
  InvalidRefreshToken: 'INVALID_REFRESH_TOKEN',

  InvalidCredentials: 'INVALID_CREDENTIALS'
} as const;