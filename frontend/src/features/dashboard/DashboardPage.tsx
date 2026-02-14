import { useEffect } from 'react';
import { ProjectsTable } from '../projects/ProjectsTable';
import { notificationConnection } from '../../lib/signalr';

export function DashboardPage() {
  useEffect(() => {
    notificationConnection.start().catch(() => undefined);
    notificationConnection.on('risk-alert', (message) => console.log('Risk alert', message));
    return () => { notificationConnection.stop(); };
  }, []);

  return (
    <div className="p-6 space-y-6">
      <h1 className="text-3xl font-bold">CEO Command Center</h1>
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-4">
        <div className="p-4 bg-slate-900 rounded">Active Projects: 147</div>
        <div className="p-4 bg-slate-900 rounded">Cost Variance: +1.7%</div>
        <div className="p-4 bg-slate-900 rounded">Portfolio Risk Index: 0.42</div>
      </div>
      <ProjectsTable />
    </div>
  );
}
