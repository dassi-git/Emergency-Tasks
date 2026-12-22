export interface Task {
  id?: number;
  description: string;
  location: string;
  priority: number;
  isHandled?: boolean;
}
