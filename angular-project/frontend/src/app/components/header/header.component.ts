import { Component } from '@angular/core';

@Component({
  selector: 'app-header',
  template: `
    <header class="header">
      <div class="container">
        <nav class="nav">
          <div class="logo">
            <a routerLink="/" class="logo-link">
              <span class="logo-text">Sistema Inteligente</span>
            </a>
          </div>
          <ul class="nav-list">
            <li class="nav-item">
              <a routerLink="/" class="nav-link" routerLinkActive="active" [routerLinkActiveOptions]="{exact: true}">Início</a>
            </li>
            <li class="nav-item">
              <a routerLink="/sobre" class="nav-link" routerLinkActive="active">Sobre</a>
            </li>
            <li class="nav-item">
              <a routerLink="/contato" class="nav-link" routerLinkActive="active">Contato</a>
            </li>
          </ul>
        </nav>
      </div>
    </header>
  `,
  styles: [`
    .header {
      background-color: #2c3e50;
      padding: 1rem 0;
      box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
      position: fixed;
      width: 100%;
      top: 0;
      z-index: 1000;
    }
    
    .nav {
      display: flex;
      justify-content: space-between;
      align-items: center;
    }
    
    .logo-link {
      color: white;
      text-decoration: none;
      font-size: 1.5rem;
      font-weight: bold;
      display: flex;
      align-items: center;
    }
    
    .logo-text {
      margin-left: 0.5rem;
    }
    
    .nav-list {
      display: flex;
      list-style: none;
      margin: 0;
      padding: 0;
    }
    
    .nav-item {
      margin-left: 2rem;
    }
    
    .nav-link {
      color: #ecf0f1;
      text-decoration: none;
      font-weight: 500;
      transition: color 0.3s;
      padding: 0.5rem 0;
      position: relative;
    }
    
    .nav-link:hover,
    .nav-link.active {
      color: #3498db;
    }
    
    .nav-link::after {
      content: '';
      position: absolute;
      bottom: 0;
      left: 0;
      width: 0;
      height: 2px;
      background-color: #3498db;
      transition: width 0.3s;
    }
    
    .nav-link:hover::after,
    .nav-link.active::after {
      width: 100%;
    }
  `]
})
export class HeaderComponent {}
