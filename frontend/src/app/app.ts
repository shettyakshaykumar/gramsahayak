import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { ApiService } from './core/api.service';
import { SpeechService } from './core/speech.service';
import { ConversationMessage } from './core/gram-sahayak.models';

@Component({
  selector: 'app-root',
  imports: [FormsModule],
  template: `
    <main class="shell">
      <header>
        <div class="brand"><span class="mark">ग</span><div><strong>Gram Sahayak</strong><small>Your Voice. Your Rights. Your Government Services.</small></div></div>
        <button class="text-button" (click)="clearConversation()">New chat</button>
      </header>

      <section class="language-bar" aria-label="Select language">
        <span>Choose language</span>
        <div class="languages">
          @for (language of languages; track language.code) {
            <button [class.active]="selectedLanguage === language.code" (click)="setLanguage(language.code)">{{ language.name }}</button>
          }
        </div>
      </section>

      <section class="hero">
        <div class="welcome">
          <p class="eyebrow">VOICE-FIRST PUBLIC ASSISTANT</p>
          <h1>{{ welcome() }}</h1>
          @if (messages().length === 0) {
            <p class="intro">Ask about government schemes in your language. You can speak or type.</p>
          }
        </div>

        @if (messages().length === 0) {
          <div class="voice-area">
            <button class="mic" [class.listening]="listening" (click)="startListening()" aria-label="Speak your question">
              <span class="mic-icon">🎙</span>
            </button>
            <strong>{{ listening ? 'Listening...' : 'Tap and speak' }}</strong>
            @if (!speech.isSupported()) { <p class="fallback">Speech recognition is unavailable here. Please type below.</p> }
            @if (voiceError) { <p class="fallback">{{ voiceError }}</p> }
          </div>
        }
      </section>

      @if (messages().length === 0) {
        <section class="quick-actions">
          <h2>Quick questions</h2>
          <div class="action-grid">
            @for (item of suggested; track item.query) {
              <button (click)="sendSuggested(item.query)"><span>{{ item.icon }}</span><strong>{{ item.label }}</strong><b>›</b></button>
            }
          </div>
        </section>
      } @else {
        <section class="chat" aria-live="polite">
          @for (message of messages(); track $index) {
            <div class="bubble-row" [class.user]="message.role === 'user'"><div class="bubble">{{ message.text }}</div></div>
          }
          @if (thinking) { <div class="bubble-row"><div class="bubble thinking"><i></i><i></i><i></i></div></div> }
          @if (followUp()) { <p class="follow-up"><span>Next question</span>{{ followUp() }}</p> }
        </section>
      }

      <footer class="composer">
        <form (submit)="$event.preventDefault(); send()">
          <button type="button" class="composer-mic" [class.listening]="listening" (click)="startListening()" aria-label="Use microphone">🎙</button>
          <input [(ngModel)]="textInput" name="message" [placeholder]="selectedLanguage === 'kn' ? 'ನಿಮ್ಮ ಪ್ರಶ್ನೆಯನ್ನು ಇಲ್ಲಿ ಟೈಪ್ ಮಾಡಿ...' : 'Type your question here...'" autocomplete="off">
          <button type="submit" class="send" [disabled]="!textInput.trim() || thinking">➤</button>
        </form>
        <small>Demo information is illustrative and must be confirmed with an official government source.</small>
      </footer>
    </main>
  `,
  styleUrl: './app.custom.scss'
})
export class App {
  readonly languages = [
    { code: 'kn', name: 'ಕನ್ನಡ', locale: 'kn-IN' },
    { code: 'hi', name: 'हिन्दी', locale: 'hi-IN' },
    { code: 'te', name: 'తెలుగు', locale: 'te-IN' },
    { code: 'ta', name: 'தமிழ்', locale: 'ta-IN' },
    { code: 'en', name: 'English', locale: 'en-IN' }
  ];

  readonly suggested = [
    { icon: '🏠', label: 'Housing assistance', query: 'I want to know about government housing assistance.' },
    { icon: '🌾', label: 'Farmer benefits', query: 'What government benefits are available for farmers?' },
    { icon: '👴', label: 'Senior citizen pension', query: 'Am I eligible for a senior citizen pension?' },
    { icon: '🧾', label: 'Ration card', query: 'What documents are required for a ration card?' }
  ];

  private readonly api = inject(ApiService);
  readonly speech = inject(SpeechService);
  selectedLanguage = 'kn';
  textInput = '';
  listening = false;
  thinking = false;
  conversationId = '';
  voiceError = '';
  messages = signal<ConversationMessage[]>([]);
  followUp = signal('');

  welcome(): string {
    if (this.selectedLanguage === 'kn') return 'ನಮಸ್ಕಾರ! ನಾನು ನಿಮಗೆ ಹೇಗೆ ಸಹಾಯ ಮಾಡಲಿ?';
    if (this.selectedLanguage === 'hi') return 'नमस्कार! मैं आपकी कैसे मदद कर सकता हूँ?';
    if (this.selectedLanguage === 'te') return 'నమస్కారం! నేను మీకు ఎలా సహాయం చేయగలను?';
    if (this.selectedLanguage === 'ta') return 'வணக்கம்! நான் உங்களுக்கு எப்படிச் உதவலாம்?';
    return 'Hello! How can I help you today?';
  }

  setLanguage(code: string): void { this.selectedLanguage = code; }

  startListening(): void {
    this.voiceError = '';
    const locale = this.languages.find(language => language.code === this.selectedLanguage)?.locale ?? 'en-IN';
    this.listening = true;
    this.speech.listen(locale, text => { this.textInput = text; this.send(text); },
      () => this.listening = false,
      message => { this.listening = false; this.voiceError = message; });
  }

  sendSuggested(query: string): void { this.send(query); }

  send(text = this.textInput): void {
    const message = text.trim();
    if (!message || this.thinking) return;
    this.messages.update(items => [...items, { role: 'user', text: message }]);
    this.textInput = ''; this.thinking = true;
    const context: Record<string, string> = {};
    if (/karnataka|ಕರ್ನಾಟಕ|कर्नाटक|కర్ణాటక|கர்நாடக/i.test(message)) context['state'] = 'Karnataka';
    if (/udupi|ಉಡುಪಿ|उडुपी|ఉడుపి|உடுப்பி/i.test(message)) context['district'] = 'Udupi';
    if (/^no$|ಇಲ್ಲ|नहीं|లేదు|இல்லை/i.test(message)) context['houseOwned'] = 'no';

    this.api.sendMessage({ message, language: this.selectedLanguage, conversationId: this.conversationId || undefined, context }).subscribe({
      next: response => {
        this.conversationId = response.conversationId;
        this.messages.update(items => [...items, { role: 'assistant', text: response.assistantResponse }]);
        this.followUp.set(response.followUpQuestion ?? ''); this.thinking = false;
        const locale = this.languages.find(language => language.code === this.selectedLanguage)?.locale ?? 'en-IN';
        this.speech.speak(response.assistantResponse, locale);
      },
      error: () => {
        this.thinking = false;
        this.messages.update(items => [...items, { role: 'assistant', text: 'Sorry, the service is unavailable right now. Please try again.' }]);
      }
    });
  }

  clearConversation(): void { this.messages.set([]); this.followUp.set(''); this.conversationId = ''; }
}
