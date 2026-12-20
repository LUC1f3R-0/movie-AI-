export interface LoginDetails {
  email: string,
  password: string
}

export interface RegisterDetails{
  name?: string | null,
  email: string,
  password: string,
  confirmPassword: string
}
