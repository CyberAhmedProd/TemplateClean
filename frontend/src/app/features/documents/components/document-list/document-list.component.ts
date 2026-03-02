import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DocumentService, Document } from '../../services/document.service';

@Component({
  selector: 'app-document-list',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="container">
      <h1>Documents</h1>
      <div class="document-list">
        <div *ngFor="let doc of documents" class="document-card">
          <h3>{{ doc.title }}</h3>
          <p>{{ doc.description }}</p>
          <small>Uploaded by: {{ doc.uploadedBy }} on {{ doc.createdAt | date }}</small>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .container {
      padding: 20px;
    }
    .document-list {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
      gap: 20px;
      margin-top: 20px;
    }
    .document-card {
      border: 1px solid #ddd;
      padding: 15px;
      border-radius: 8px;
    }
  `]
})
export class DocumentListComponent implements OnInit {
  documents: Document[] = [];

  constructor(private documentService: DocumentService) {}

  ngOnInit(): void {
    this.loadDocuments();
  }

  loadDocuments(): void {
    this.documentService.getDocuments().subscribe({
      next: (docs) => this.documents = docs,
      error: (err) => console.error('Error loading documents', err)
    });
  }
}
