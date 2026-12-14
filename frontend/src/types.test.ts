import { describe, expect, it } from 'vitest';
import { formatDate, PRIORITY_LABELS, STATUS_LABELS } from './types';

describe('rótulos em pt-BR', () => {
  it('traduz status e prioridades', () => {
    expect(STATUS_LABELS.EmAndamento).toBe('Em andamento');
    expect(STATUS_LABELS.AguardandoSolicitante).toBe('Aguardando solicitante');
    expect(PRIORITY_LABELS.Media).toBe('Média');
    expect(PRIORITY_LABELS.Critica).toBe('Crítica');
  });

  it('formata data no padrão brasileiro', () => {
    const formatted = formatDate('2026-12-14T15:30:00Z');
    expect(formatted).toMatch(/14\/12\/2026/);
  });
});
