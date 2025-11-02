import { Component } from '@angular/core';

@Component({
  selector: 'app-sobre',
  template: `
    <section class="about-section">
      <div class="container">
        <div class="about-header">
          <h1>Sobre Nós</h1>
          <p class="lead">Conheça mais sobre a nossa empresa e nossa missão</p>
        </div>
        
        <div class="about-content">
          <div class="about-image">
            <img src="https://via.placeholder.com/500x350" alt="Nossa Equipe" class="img-fluid">
          </div>
          
          <div class="about-text">
            <h2>Nossa História</h2>
            <p>Fundada em 2023, a Sistema Inteligente nasceu da paixão por criar soluções inovadoras que transformam negócios. Começamos como uma pequena equipe de desenvolvedores e hoje somos referência em desenvolvimento de software personalizado.</p>
            
            <h2>Nossa Missão</h2>
            <p>Nossa missão é fornecer soluções tecnológicas de alta qualidade que impulsionem o crescimento dos nossos clientes, tornando seus processos mais eficientes e inovadores.</p>
            
            <h2>Nossos Valores</h2>
            <ul class="values-list">
              <li>Inovação constante</li>
              <li>Compromisso com a qualidade</li>
              <li>Foco no cliente</li>
              <li>Ética e transparência</li>
              <li>Trabalho em equipe</li>
            </ul>
          </div>
        </div>
        
        <div class="team-section">
          <h2>Conheça Nossa Equipe</h2>
          <div class="team-grid">
            <div class="team-member">
              <div class="member-image">
                <img src="https://via.placeholder.com/150" alt="Membro da Equipe" class="img-circle">
              </div>
              <h3>João Silva</h3>
              <p class="position">CEO & Fundador</p>
            </div>
            <div class="team-member">
              <div class="member-image">
                <img src="https://via.placeholder.com/150" alt="Membro da Equipe" class="img-circle">
              </div>
              <h3>Maria Santos</h3>
              <p class="position">CTO</p>
            </div>
            <div class="team-member">
              <div class="member-image">
                <img src="https://via.placeholder.com/150" alt="Membro da Equipe" class="img-circle">
              </div>
              <h3>Carlos Oliveira</h3>
              <p class="position">Desenvolvedor Sênior</p>
            </div>
          </div>
        </div>
      </div>
    </section>
  `,
  styles: [`
    .about-section {
      padding: 2rem 0 4rem;
    }
    
    .about-header {
      text-align: center;
      margin-bottom: 3rem;
    }
    
    .about-header h1 {
      color: #2c3e50;
      font-size: 2.5rem;
      margin-bottom: 1rem;
    }
    
    .lead {
      font-size: 1.25rem;
      color: #7f8c8d;
    }
    
    .about-content {
      display: flex;
      flex-wrap: wrap;
      gap: 3rem;
      margin-bottom: 4rem;
    }
    
    .about-image {
      flex: 1;
      min-width: 300px;
    }
    
    .about-text {
      flex: 2;
      min-width: 300px;
    }
    
    .about-text h2 {
      color: #2c3e50;
      margin: 2rem 0 1rem;
      font-size: 1.75rem;
    }
    
    .about-text p {
      line-height: 1.8;
      color: #555;
      margin-bottom: 1.5rem;
    }
    
    .values-list {
      list-style: none;
      padding: 0;
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
      gap: 1rem;
    }
    
    .values-list li {
      background-color: #f8f9fa;
      padding: 1rem;
      border-radius: 4px;
      position: relative;
      padding-left: 2rem;
    }
    
    .values-list li::before {
      content: '✓';
      color: #3498db;
      position: absolute;
      left: 0.75rem;
      font-weight: bold;
    }
    
    .team-section {
      margin-top: 4rem;
      text-align: center;
    }
    
    .team-section h2 {
      color: #2c3e50;
      margin-bottom: 2rem;
    }
    
    .team-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
      gap: 2rem;
      margin-top: 2rem;
    }
    
    .team-member {
      background: white;
      padding: 2rem;
      border-radius: 8px;
      box-shadow: 0 4px 6px rgba(0, 0, 0, 0.05);
      transition: transform 0.3s ease;
    }
    
    .team-member:hover {
      transform: translateY(-5px);
    }
    
    .member-image {
      width: 150px;
      height: 150px;
      margin: 0 auto 1.5rem;
      border-radius: 50%;
      overflow: hidden;
      border: 4px solid #3498db;
    }
    
    .img-circle {
      width: 100%;
      height: 100%;
      object-fit: cover;
    }
    
    .team-member h3 {
      color: #2c3e50;
      margin: 1rem 0 0.5rem;
    }
    
    .position {
      color: #7f8c8d;
      font-style: italic;
    }
    
    @media (max-width: 768px) {
      .about-content {
        flex-direction: column;
      }
      
      .about-image, 
      .about-text {
        width: 100%;
      }
    }
  `]
})
export class SobreComponent {}
