export interface APIResponse<T = null> {
  success: boolean;
  message: string;
  data: T | null;
}
