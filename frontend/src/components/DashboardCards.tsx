import type { Dashboard } from '../types';
import { PRIORITY_LABELS, PRIORITIES, STATUSES, STATUS_LABELS } from '../types';

export default function DashboardCards({ dashboard }: { dashboard: Dashboard }) {
  return (
    <section className="dashboard">
      <div className="card stat">
        <span className="stat-value">{dashboard.total}</span>
        <span className="stat-label">Total de chamados</span>
      </div>
      <div className="card stat">
        <span className="stat-value">{dashboard.open}</span>
        <span className="stat-label">Em aberto</span>
      </div>
      {STATUSES.map((status) => (
        <div className="card stat" key={status}>
          <span className="stat-value">{dashboard.byStatus[status] ?? 0}</span>
          <span className="stat-label">{STATUS_LABELS[status]}</span>
        </div>
      ))}
      {PRIORITIES.map((priority) => (
        <div className="card stat" key={priority}>
          <span className="stat-value">{dashboard.byPriority[priority] ?? 0}</span>
          <span className="stat-label">Prioridade {PRIORITY_LABELS[priority].toLowerCase()}</span>
        </div>
      ))}
    </section>
  );
}
