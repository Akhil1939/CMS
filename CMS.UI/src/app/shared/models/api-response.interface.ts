export interface ApiResponse<T> {
  message: string,
  success: boolean,
  errors: T,
  data: T,
  statusCode: number
}
