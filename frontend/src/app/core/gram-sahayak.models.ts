export interface ConversationMessage {
  role: 'user' | 'assistant';
  text: string;
}

export interface ConversationRequest {
  message: string;
  language: string;
  conversationId?: string;
  context?: Record<string, string>;
}

export interface ConversationResponse {
  assistantResponse: string;
  conversationId: string;
  followUpQuestion?: string;
  suggestedNextActions: string[];
  responseLanguage: string;
  relatedSchemeIds?: string[];
}
