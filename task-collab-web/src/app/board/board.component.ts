import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService, TaskItem, TaskStatus } from '../core/api.service';

@Component({
  standalone: true,
  selector: 'app-board',
  imports: [CommonModule],
  template: `
  <div class="container">
    <div class="header">
      <h2>Project Board</h2>
      <button (click)="reload()">Reload</button>
    </div>
    <div class="board" *ngIf="loaded()">
      <div class="column" *ngFor="let col of columns">
        <h3>{{col}}</h3>
        <div class="card" *ngFor="let t of tasks()[col]">
          <strong>#{{t.id}} {{t.title}}</strong>
          <div>{{t.description}}</div>
          <small>Status: {{t.status}}</small><br>
          <button *ngFor="let s of columns" (click)="move(t, s)" [disabled]="s===t.status">{{s}}</button>
        </div>
      </div>
    </div>
  </div>`
})
export class BoardComponent {
  columns: TaskStatus[] = ['Backlog', 'InProgress', 'Review', 'Done'];
  tasks = signal<Record<string, TaskItem[]>>({ Backlog: [], InProgress: [], Review: [], Done: [] });
  loaded = signal(false);
  workspaceId = 1;
  projectId = 1;

  constructor(private api: ApiService) { this.reload(); }

  reload() {
    const all: Record<string, TaskItem[]> = { Backlog: [], InProgress: [], Review: [], Done: [] };
    this.api.getTasks(this.projectId).subscribe(list => {
      list.forEach(t => all[t.status].push(t));
      this.tasks.set(all);
      this.loaded.set(true);
    });
  }

  move(t: TaskItem, status: TaskStatus) {
    this.api.moveTask(t.id, status).subscribe(() => this.reload());
  }
}
