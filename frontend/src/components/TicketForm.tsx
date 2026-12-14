import { useState } from 'react';
import type { Ticket, TicketFormData } from '../types';
import { CATEGORIES, PRIORITIES, PRIORITY_LABELS } from '../types';

interface Props {
  initial?: Ticket;
  onSubmit: (data: TicketFormData) => Promise<void>;
  onCancel: () => void;
}

export default function TicketForm({ initial, onSubmit, onCancel }: Props) {
  const [form, setForm] = useState<TicketFormData>({
    title: initial?.title ?? '',
    description: initial?.description ?? '',
    requester: initial?.requester ?? '',
    category: initial?.category ?? 'Software',
    priority: initial?.priority ?? 'Media',
    assignee: initial?.assignee ?? ''
  });
  const [error, setError] = useState('');
  const [saving, setSaving] = useState(false);

  function update<K extends keyof TicketFormData>(field: K, value: TicketFormData[K]) {
    setForm((current) => ({ ...current, [field]: value }));
  }

  async function handleSubmit(event: React.FormEvent) {
    event.preventDefault();
    setError('');
    setSaving(true);
    try {
      await onSubmit(form);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Não foi possível salvar.');
    } finally {
      setSaving(false);
    }
  }

  return (
    <form className="card form" onSubmit={handleSubmit}>
      <h2>{initial ? `Editar chamado #${initial.id}` : 'Novo chamado'}</h2>

      <label>
        Título
        <input value={form.title} onChange={(e) => update('title', e.target.value)} required maxLength={160} />
      </label>
      <label>
        Descrição do problema
        <textarea
          value={form.description}
          onChange={(e) => update('description', e.target.value)}
          required
          minLength={10}
          rows={4}
        />
      </label>
      <div className="form-row">
        <label>
          Solicitante
          <input value={form.requester} onChange={(e) => update('requester', e.target.value)} required maxLength={120} />
        </label>
        <label>
          Responsável
          <input value={form.assignee} onChange={(e) => update('assignee', e.target.value)} maxLength={120} placeholder="Opcional" />
        </label>
      </div>
      <div className="form-row">
        <label>
          Categoria
          <select value={form.category} onChange={(e) => update('category', e.target.value as TicketFormData['category'])}>
            {CATEGORIES.map((category) => (
              <option key={category} value={category}>{category}</option>
            ))}
          </select>
        </label>
        <label>
          Prioridade
          <select value={form.priority} onChange={(e) => update('priority', e.target.value as TicketFormData['priority'])}>
            {PRIORITIES.map((priority) => (
              <option key={priority} value={priority}>{PRIORITY_LABELS[priority]}</option>
            ))}
          </select>
        </label>
      </div>

      {error && <p className="error">{error}</p>}

      <div className="actions">
        <button type="submit" disabled={saving}>{saving ? 'Salvando…' : 'Salvar chamado'}</button>
        <button type="button" className="secondary" onClick={onCancel}>Cancelar</button>
      </div>
    </form>
  );
}
