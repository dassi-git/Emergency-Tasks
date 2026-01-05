export interface Task {
  id?: number;
  description: string;
  location: string;
  priority: number;
  isCompleted?: boolean;
}
