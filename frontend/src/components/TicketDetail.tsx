import { useState } from 'react';
import type { Ticket, TicketStatus } from '../types';
import { formatDate, PRIORITY_LABELS, STATUSES, STATUS_LABELS } from '../types';

interface Props {
  ticket: Ticket;
  onBack: () => void;
  onEdit: () => void;
  onDelete: () => Promise<void>;
  onChangeStatus: (status: TicketStatus) => Promise<void>;
  onAddComment: (message: string) => Promise<void>;
}

export default function TicketDetail({ ticket, onBack, onEdit, onDelete, onChangeStatus, onAddComment }: Props) {
  const [comment, setComment] = useState('');
  const [error, setError] = useState('');

  async function run(action: () => Promise<void>) {
    setError('');
    try {
      await action();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Operação não concluída.');
    }
  }

  return (
    <section className="card detail">
      <button type="button" className="link" onClick={onBack}>← Voltar para a lista</button>
      <h2>#{ticket.id} — {ticket.title}</h2>
      <p>{ticket.description}</p>

      <dl className="meta">
        <div><dt>Solicitante</dt><dd>{ticket.requester}</dd></div>
        <div><dt>Categoria</dt><dd>{ticket.category}</dd></div>
        <div><dt>Prioridade</dt><dd>{PRIORITY_LABELS[ticket.priority]}</dd></div>
        <div><dt>Status</dt><dd>{STATUS_LABELS[ticket.status]}</dd></div>
        <div><dt>Responsável</dt><dd>{ticket.assignee ?? 'Não atribuído'}</dd></div>
        <div><dt>Aberto em</dt><dd>{formatDate(ticket.createdAt)}</dd></div>
        <div><dt>Atualizado em</dt><dd>{formatDate(ticket.updatedAt)}</dd></div>
      </dl>

      <div className="form-row">
        <label>
          Mudar status
          <select
            value={ticket.status}
            onChange={(e) => run(() => onChangeStatus(e.target.value as TicketStatus))}
          >
            {STATUSES.map((status) => (
              <option key={status} value={status}>{STATUS_LABELS[status]}</option>
            ))}
          </select>
        </label>
      </div>

      <div className="actions">
        <button type="button" onClick={onEdit}>Editar chamado</button>
        <button
          type="button"
          className="danger"
          onClick={() => {
            if (window.confirm('Excluir este chamado?')) run(onDelete);
          }}
        >
          Excluir
        </button>
      </div>

      {error && <p className="error">{error}</p>}

      <h3>Comentários e atualizações</h3>
      {ticket.comments && ticket.comments.length > 0 ? (
        <ul className="comments">
          {ticket.comments.map((item) => (
            <li key={item.id}>
              <strong>{item.author}</strong>
              <span className="muted small"> · {formatDate(item.createdAt)}</span>
              <p>{item.message}</p>
            </li>
          ))}
        </ul>
      ) : (
        <p className="muted">Nenhum comentário ainda.</p>
      )}

      <form
        className="comment-form"
        onSubmit={(event) => {
          event.preventDefault();
          run(async () => {
            await onAddComment(comment);
            setComment('');
          });
        }}
      >
        <label>
          Novo comentário
          <textarea value={comment} onChange={(e) => setComment(e.target.value)} required minLength={2} rows={3} />
        </label>
        <button type="submit">Adicionar comentário</button>
      </form>
    </section>
  );
}
