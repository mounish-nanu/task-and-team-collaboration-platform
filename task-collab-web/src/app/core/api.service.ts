import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

const API = 'http://localhost:5000/api';

export interface AuthResponse { token: string; userId: number; email: string; fullName: string; role: string; }
export type TaskStatus = 'Backlog' | 'InProgress' | 'Review' | 'Done';
export interface TaskItem { id:number; title:string; description?:string; status:TaskStatus; priority:string; dueDate?:string; assigneeId?:number; projectId:number; }
export interface Project { id:number; workspaceId:number; name:string; description?:string; }

@Injectable({ providedIn: 'root' })
export class ApiService {
  constructor(private http: HttpClient) {}

  login(email: string, password: string) {
    return this.http.post<AuthResponse>(`${API}/auth/login`, { email, password });
  }

  // For demo we pick first workspace, first project
  getProjects(workspaceId: number) { return this.http.get<Project[]>(`${API}/workspaces/${workspaceId}/projects`); }
  getTasks(projectId: number, status?: string) {
    const params: any = {};
    if (status) params.status = status;
    return this.http.get<TaskItem[]>(`${API}/projects/${projectId}/tasks`, { params });
  }
  moveTask(id:number, status: TaskStatus) {
    return this.http.patch(`${API}/tasks/${id}/move`, { status });
  }
}
