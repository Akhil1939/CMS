export interface ValidateTokenResponse {
  isValid: boolean,
  isExpired: boolean,
  isRememberMe: boolean,
  resturantName?: string,
  resturantId?: number,
  resturantLogo?: string
}
