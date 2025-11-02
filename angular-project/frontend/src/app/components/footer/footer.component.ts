import { Component } from '@angular/core';

@Component({
  selector: 'app-footer',
  template: `
    <footer class="footer">
      <div class="container">
        <div class="footer-content">
          <div class="footer-section">
            <h3>Sistema Inteligente</h3>
            <p>Soluções inovadoras para o seu negócio</p>
          </div>
          <div class="footer-section">
            <h4>Links Rápidos</h4>
            <ul class="footer-links">
              <li><a routerLink="/">Início</a></li>
              <li><a routerLink="/sobre">Sobre Nós</a></li>
              <li><a routerLink="/contato">Contato</a></li>
            </ul>
          </div>
          <div class="footer-section">
            <h4>Contato</h4>
            <p>Email: contato@sistemainteligente.com</p>
            <p>Telefone: (11) 99999-9999</p>
          </div>
        </div>
        <div class="footer-bottom">
          <p>&copy; {{ currentYear }} Sistema Inteligente. Todos os direitos reservados.</p>
        </div>
      </div>
    </footer>
  `,
  styles: [`
    .footer {
      background-color: #2c3e50;
      color: #ecf0f1;
      padding: 3rem 0 1rem;
      margin-top: 2rem;
    }
    
    .footer-content {
      display: flex;
      flex-wrap: wrap;
      justify-content: space-between;
      margin-bottom: 2rem;
    }
    
    .footer-section {
      flex: 1;
      min-width: 200px;
      margin-bottom: 1.5rem;
      padding: 0 1rem;
    }
    
    .footer h3, 
    .footer h4 {
      color: #3498db;
      margin-bottom: 1rem;
    }
    
    .footer p {
      margin: 0.5rem 0;
      line-height: 1.6;
    }
    
    .footer-links {
      list-style: none;
      padding: 0;
      margin: 0;
    }
    
    .footer-links li {
      margin-bottom: 0.5rem;
    }
    
    .footer-links a {
      color: #ecf0f1;
      text-decoration: none;
      transition: color 0.3s;
    }
    
    .footer-links a:hover {
      color: #3498db;
    }
    
    .footer-bottom {
      text-align: center;
      padding-top: 1.5rem;
      border-top: 1px solid rgba(255, 255, 255, 0.1);
      font-size: 0.9rem;
    }
    
    @media (max-width: 768px) {
      .footer-content {
        flex-direction: column;
      }
      
      .footer-section {
        margin-bottom: 2rem;
      }
    }
  `]
})
export class FooterComponent {
  currentYear: number = new Date().getFullYear();
}
