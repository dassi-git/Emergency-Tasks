import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TaskService } from './services/task.service';
import { Task } from './models/task.model';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  tasks: Task[] = [];
  showOnlyCritical = false;
  
  newTask: Task = {
    description: '',
    location: '',
    priority: 1
  };

  constructor(private taskService: TaskService) { }

  ngOnInit(): void {
    this.loadAllTasks();
  }

  loadAllTasks(): void {
    this.showOnlyCritical = false;
    this.taskService.getAllTasks().subscribe({
      next: (data) => {
        this.tasks = data;
      },
      error: (error) => {
        console.error('Error loading tasks:', error);
        alert('Error loading tasks. Please ensure the server is running.');
      }
    });
  }

  loadCriticalTasks(): void {
    this.showOnlyCritical = true;
    this.taskService.getCriticalTasks().subscribe({
      next: (data) => {
        this.tasks = data;
      },
      error: (error) => {
        console.error('Error loading critical tasks:', error);
        alert('Error loading critical tasks.');
      }
    });
  }

  addTask(): void {
    if (!this.newTask.description || !this.newTask.location) {
      alert('Please fill all fields');
      return;
    }

    this.taskService.addTask(this.newTask).subscribe({
      next: (addedTask) => {
        alert('Task added successfully!');
        this.newTask = {
          description: '',
          location: '',
          priority: 1
        };
        if (this.showOnlyCritical) {
          this.loadCriticalTasks();
        } else {
          this.loadAllTasks();
        }
      },
      error: (error) => {
        console.error('Error adding task:', error);
        alert('Error adding task.');
      }
    });
  }

  getRowStyle(task: Task): any {
    return {
      'background-color': task.priority === 5 ? '#ffcccc' : 'transparent'
    };
  }
}
