import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';

@Component({
  selector: 'app-contato',
  template: `
    <section class="contact-section">
      <div class="container">
        <div class="contact-header">
          <h1>Entre em Contato</h1>
          <p class="lead">Tem alguma dúvida ou sugestão? Mande uma mensagem!</p>
        </div>
        
        <div class="contact-content">
          <div class="contact-info">
            <h2>Informações de Contato</h2>
            <p>Estamos sempre disponíveis para ajudar. Entre em contato conosco através dos canais abaixo ou preencha o formulário ao lado.</p>
            
            <div class="contact-method">
              <div class="contact-icon">
                <i>📍</i>
              </div>
              <div class="contact-text">
                <h3>Endereço</h3>
                <p>Rua Exemplo, 1234<br>São Paulo - SP<br>CEP: 01234-567</p>
              </div>
            </div>
            
            <div class="contact-method">
              <div class="contact-icon">
                <i>📧</i>
              </div>
              <div class="contact-text">
                <h3>Email</h3>
                <p>contato@sistemainteligente.com</p>
              </div>
            </div>
            
            <div class="contact-method">
              <div class="contact-icon">
                <i>📞</i>
              </div>
              <div class="contact-text">
                <h3>Telefone</h3>
                <p>(11) 99999-9999</p>
              </div>
            </div>
            
            <div class="social-links">
              <a href="#" class="social-link" aria-label="Facebook">
                <i>f</i>
              </a>
              <a href="#" class="social-link" aria-label="Twitter">
                <i>t</i>
              </a>
              <a href="#" class="social-link" aria-label="LinkedIn">
                <i>in</i>
              </a>
              <a href="#" class="social-link" aria-label="Instagram">
                <i>ig</i>
              </a>
            </div>
          </div>
          
          <div class="contact-form-container">
            <h2>Envie uma Mensagem</h2>
            <form [formGroup]="contactForm" (ngSubmit)="onSubmit()" class="contact-form">
              <div class="form-group">
                <label for="name">Nome</label>
                <input 
                  type="text" 
                  id="name" 
                  formControlName="name" 
                  placeholder="Seu nome completo"
                  [class.error]="contactForm.get('name')?.invalid && contactForm.get('name')?.touched"
                >
                <div 
                  class="error-message" 
                  *ngIf="contactForm.get('name')?.invalid && contactForm.get('name')?.touched"
                >
                  Por favor, insira seu nome
                </div>
              </div>
              
              <div class="form-group">
                <label for="email">Email</label>
                <input 
                  type="email" 
                  id="email" 
                  formControlName="email" 
                  placeholder="seu@email.com"
                  [class.error]="contactForm.get('email')?.invalid && contactForm.get('email')?.touched"
                >
                <div 
                  class="error-message" 
                  *ngIf="contactForm.get('email')?.invalid && contactForm.get('email')?.touched"
                >
                  Por favor, insira um email válido
                </div>
              </div>
              
              <div class="form-group">
                <label for="subject">Assunto</label>
                <input 
                  type="text" 
                  id="subject" 
                  formControlName="subject" 
                  placeholder="Qual o assunto?"
                  [class.error]="contactForm.get('subject')?.invalid && contactForm.get('subject')?.touched"
                >
                <div 
                  class="error-message" 
                  *ngIf="contactForm.get('subject')?.invalid && contactForm.get('subject')?.touched"
                >
                  Por favor, insira um assunto
                </div>
              </div>
              
              <div class="form-group">
                <label for="message">Mensagem</label>
                <textarea 
                  id="message" 
                  formControlName="message" 
                  rows="5"
                  placeholder="Sua mensagem aqui..."
                  [class.error]="contactForm.get('message')?.invalid && contactForm.get('message')?.touched"
                ></textarea>
                <div 
                  class="error-message" 
                  *ngIf="contactForm.get('message')?.invalid && contactForm.get('message')?.touched"
                >
                  Por favor, insira sua mensagem
                </div>
              </div>
              
              <button 
                type="submit" 
                class="submit-btn"
                [disabled]="contactForm.invalid || isSubmitting"
              >
                {{ isSubmitting ? 'Enviando...' : 'Enviar Mensagem' }}
              </button>
              
              <div 
                class="success-message" 
                *ngIf="isSuccess"
              >
                Mensagem enviada com sucesso! Entraremos em contato em breve.
              </div>
            </form>
          </div>
        </div>
      </div>
    </section>
  `,
  styles: [`
    .contact-section {
      padding: 4rem 0;
    }
    
    .contact-header {
      text-align: center;
      margin-bottom: 3rem;
    }
    
    .contact-header h1 {
      color: #2c3e50;
      font-size: 2.5rem;
      margin-bottom: 1rem;
    }
    
    .lead {
      font-size: 1.25rem;
      color: #7f8c8d;
    }
    
    .contact-content {
      display: flex;
      flex-wrap: wrap;
      gap: 3rem;
    }
    
    .contact-info, 
    .contact-form-container {
      flex: 1;
      min-width: 300px;
    }
    
    .contact-info h2,
    .contact-form-container h2 {
      color: #2c3e50;
      margin-bottom: 1.5rem;
      font-size: 1.75rem;
    }
    
    .contact-info p {
      color: #555;
      line-height: 1.8;
      margin-bottom: 2rem;
    }
    
    .contact-method {
      display: flex;
      align-items: flex-start;
      margin-bottom: 1.5rem;
    }
    
    .contact-icon {
      font-size: 1.5rem;
      color: #3498db;
      margin-right: 1rem;
      width: 40px;
      text-align: center;
    }
    
    .contact-text h3 {
      color: #2c3e50;
      margin: 0 0 0.5rem;
      font-size: 1.1rem;
    }
    
    .contact-text p {
      margin: 0;
      color: #555;
    }
    
    .social-links {
      display: flex;
      gap: 1rem;
      margin-top: 2rem;
    }
    
    .social-link {
      display: flex;
      align-items: center;
      justify-content: center;
      width: 40px;
      height: 40px;
      background-color: #f8f9fa;
      color: #2c3e50;
      border-radius: 50%;
      text-decoration: none;
      transition: all 0.3s ease;
    }
    
    .social-link:hover {
      background-color: #3498db;
      color: white;
      transform: translateY(-3px);
    }
    
    .contact-form {
      background: white;
      padding: 2rem;
      border-radius: 8px;
      box-shadow: 0 4px 6px rgba(0, 0, 0, 0.05);
    }
    
    .form-group {
      margin-bottom: 1.5rem;
    }
    
    .form-group label {
      display: block;
      margin-bottom: 0.5rem;
      color: #2c3e50;
      font-weight: 500;
    }
    
    .form-group input,
    .form-group textarea {
      width: 100%;
      padding: 0.75rem 1rem;
      border: 1px solid #ddd;
      border-radius: 4px;
      font-size: 1rem;
      transition: border-color 0.3s ease;
    }
    
    .form-group input:focus,
    .form-group textarea:focus {
      outline: none;
      border-color: #3498db;
      box-shadow: 0 0 0 3px rgba(52, 152, 219, 0.2);
    }
    
    .form-group input.error,
    .form-group textarea.error {
      border-color: #e74c3c;
    }
    
    .error-message {
      color: #e74c3c;
      font-size: 0.875rem;
      margin-top: 0.5rem;
    }
    
    .submit-btn {
      background-color: #3498db;
      color: white;
      border: none;
      padding: 0.75rem 2rem;
      font-size: 1rem;
      font-weight: 500;
      border-radius: 4px;
      cursor: pointer;
      transition: background-color 0.3s ease, transform 0.2s ease;
      width: 100%;
    }
    
    .submit-btn:hover:not(:disabled) {
      background-color: #2980b9;
      transform: translateY(-2px);
    }
    
    .submit-btn:disabled {
      background-color: #bdc3c7;
      cursor: not-allowed;
    }
    
    .success-message {
      background-color: #2ecc71;
      color: white;
      padding: 1rem;
      border-radius: 4px;
      margin-top: 1.5rem;
      text-align: center;
      animation: fadeIn 0.5s ease;
    }
    
    @keyframes fadeIn {
      from { opacity: 0; transform: translateY(10px); }
      to { opacity: 1; transform: translateY(0); }
    }
    
    @media (max-width: 768px) {
      .contact-content {
        flex-direction: column;
      }
      
      .contact-info,
      .contact-form-container {
        width: 100%;
      }
    }
  `]
})
export class ContatoComponent {
  contactForm: FormGroup;
  isSubmitting = false;
  isSuccess = false;

  constructor(private fb: FormBuilder) {
    this.contactForm = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(3)]],
      email: ['', [Validators.required, Validators.email]],
      subject: ['', [Validators.required, Validators.minLength(5)]],
      message: ['', [Validators.required, Validators.minLength(10)]]
    });
  }

  onSubmit() {
    if (this.contactForm.valid) {
      this.isSubmitting = true;
      
      // Simular envio do formulário
      setTimeout(() => {
        console.log('Formulário enviado:', this.contactForm.value);
        this.isSubmitting = false;
        this.isSuccess = true;
        this.contactForm.reset();
        
        // Resetar mensagem de sucesso após 5 segundos
        setTimeout(() => {
          this.isSuccess = false;
        }, 5000);
      }, 1500);
    }
  }
}
