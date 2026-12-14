export type TicketStatus =
  | 'Aberto'
  | 'EmAndamento'
  | 'AguardandoSolicitante'
  | 'Resolvido'
  | 'Fechado';

export type TicketPriority = 'Baixa' | 'Media' | 'Alta' | 'Critica';

export type TicketCategory =
  | 'Hardware'
  | 'Software'
  | 'Rede'
  | 'Acesso'
  | 'Impressora'
  | 'Outro';

export interface TicketComment {
  id: number;
  author: string;
  message: string;
  createdAt: string;
}

export interface Ticket {
  id: number;
  title: string;
  description: string;
  requester: string;
  category: TicketCategory;
  priority: TicketPriority;
  status: TicketStatus;
  assignee: string | null;
  createdAt: string;
  updatedAt: string;
  commentsCount: number;
  comments: TicketComment[] | null;
}

export interface TicketFormData {
  title: string;
  description: string;
  requester: string;
  category: TicketCategory;
  priority: TicketPriority;
  assignee: string;
}

export interface Dashboard {
  total: number;
  open: number;
  byStatus: Record<string, number>;
  byPriority: Record<string, number>;
}

export interface Session {
  token: string;
  name: string;
  email: string;
  role: string;
}

export const STATUS_LABELS: Record<TicketStatus, string> = {
  Aberto: 'Aberto',
  EmAndamento: 'Em andamento',
  AguardandoSolicitante: 'Aguardando solicitante',
  Resolvido: 'Resolvido',
  Fechado: 'Fechado'
};

export const PRIORITY_LABELS: Record<TicketPriority, string> = {
  Baixa: 'Baixa',
  Media: 'Média',
  Alta: 'Alta',
  Critica: 'Crítica'
};

export const STATUSES = Object.keys(STATUS_LABELS) as TicketStatus[];
export const PRIORITIES = Object.keys(PRIORITY_LABELS) as TicketPriority[];
export const CATEGORIES: TicketCategory[] = [
  'Hardware',
  'Software',
  'Rede',
  'Acesso',
  'Impressora',
  'Outro'
];

export function formatDate(iso: string): string {
  return new Date(iso).toLocaleString('pt-BR', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  });
}
