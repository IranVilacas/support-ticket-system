import { useState } from 'react';
import LoginPage from './pages/LoginPage';
import TicketsPage from './pages/TicketsPage';
import { loadSession, saveSession } from './services/api';
import type { Session } from './types';

export default function App() {
  const [session, setSession] = useState<Session | null>(() => loadSession());

  if (!session) return <LoginPage onLogin={setSession} />;

  return (
    <TicketsPage
      session={session}
      onLogout={() => {
        saveSession(null);
        setSession(null);
      }}
    />
  );
}
