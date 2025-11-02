import { Component } from '@angular/core';

@Component({
  selector: 'app-home',
  template: `
    <section class="hero">
      <div class="container">
        <div class="hero-content">
          <h1>Bem-vindo ao Sistema Inteligente</h1>
          <p class="lead">Soluções inovadoras para impulsionar o seu negócio</p>
          <div class="cta-buttons">
            <a routerLink="/sobre" class="btn btn-primary">Saiba Mais</a>
            <a routerLink="/contato" class="btn btn-outline">Entre em Contato</a>
          </div>
        </div>
      </div>
    </section>

    <section class="features">
      <div class="container">
        <h2 class="section-title">Nossos Diferenciais</h2>
        <div class="features-grid">
          <div class="feature-card">
            <div class="feature-icon">🚀</div>
            <h3>Alta Performance</h3>
            <p>Soluções otimizadas para máxima velocidade e eficiência.</p>
          </div>
          <div class="feature-card">
            <div class="feature-icon">💡</div>
            <h3>Inovação</h3>
            <p>Tecnologias de ponta para manter você à frente da concorrência.</p>
          </div>
          <div class="feature-card">
            <div class="feature-icon">🛡️</div>
            <h3>Segurança</h3>
            <p>Proteção avançada para seus dados mais importantes.</p>
          </div>
        </div>
      </div>
    </section>

    <section class="cta">
      <div class="container">
        <h2>Pronto para transformar seu negócio?</h2>
        <p>Entre em contato conosco e descubra como podemos ajudar você a alcançar seus objetivos.</p>
        <a routerLink="/contato" class="btn btn-light">Fale Conosco</a>
      </div>
    </section>
  `,
  styles: [`
    .hero {
      background: linear-gradient(135deg, #3498db, #2c3e50);
      color: white;
      padding: 6rem 0;
      text-align: center;
      margin-top: 60px; /* Ajuste para o header fixo */
    }
    
    .hero-content {
      max-width: 800px;
      margin: 0 auto;
    }
    
    .hero h1 {
      font-size: 3rem;
      margin-bottom: 1.5rem;
      line-height: 1.2;
    }
    
    .lead {
      font-size: 1.25rem;
      margin-bottom: 2rem;
      opacity: 0.9;
    }
    
    .cta-buttons {
      display: flex;
      gap: 1rem;
      justify-content: center;
      flex-wrap: wrap;
    }
    
    .btn {
      display: inline-block;
      padding: 0.75rem 1.5rem;
      border-radius: 4px;
      font-weight: 500;
      text-decoration: none;
      transition: all 0.3s ease;
      text-align: center;
    }
    
    .btn-primary {
      background-color: #e74c3c;
      color: white;
      border: 2px solid #e74c3c;
    }
    
    .btn-primary:hover {
      background-color: #c0392b;
      border-color: #c0392b;
      transform: translateY(-2px);
      box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
    }
    
    .btn-outline {
      background-color: transparent;
      color: white;
      border: 2px solid white;
    }
    
    .btn-outline:hover {
      background-color: rgba(255, 255, 255, 0.1);
      transform: translateY(-2px);
    }
    
    .features {
      padding: 5rem 0;
      background-color: #f8f9fa;
    }
    
    .section-title {
      text-align: center;
      margin-bottom: 3rem;
      color: #2c3e50;
      font-size: 2.25rem;
    }
    
    .features-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
      gap: 2rem;
    }
    
    .feature-card {
      background: white;
      padding: 2rem;
      border-radius: 8px;
      text-align: center;
      box-shadow: 0 4px 6px rgba(0, 0, 0, 0.05);
      transition: transform 0.3s ease, box-shadow 0.3s ease;
    }
    
    .feature-card:hover {
      transform: translateY(-5px);
      box-shadow: 0 8px 15px rgba(0, 0, 0, 0.1);
    }
    
    .feature-icon {
      font-size: 2.5rem;
      margin-bottom: 1.5rem;
    }
    
    .feature-card h3 {
      color: #2c3e50;
      margin-bottom: 1rem;
    }
    
    .feature-card p {
      color: #7f8c8d;
      line-height: 1.6;
    }
    
    .cta {
      background-color: #2c3e50;
      color: white;
      text-align: center;
      padding: 5rem 0;
    }
    
    .cta h2 {
      margin-bottom: 1.5rem;
      font-size: 2.25rem;
    }
    
    .cta p {
      max-width: 600px;
      margin: 0 auto 2rem;
      font-size: 1.1rem;
      opacity: 0.9;
    }
    
    .btn-light {
      background-color: white;
      color: #2c3e50;
      border: 2px solid white;
    }
    
    .btn-light:hover {
      background-color: transparent;
      color: white;
    }
    
    @media (max-width: 768px) {
      .hero h1 {
        font-size: 2.25rem;
      }
      
      .lead {
        font-size: 1.1rem;
      }
      
      .cta-buttons {
        flex-direction: column;
        align-items: center;
      }
      
      .btn {
        width: 100%;
        max-width: 250px;
      }
    }
  `]
})
export class HomeComponent {}
