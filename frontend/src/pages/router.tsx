import { Routes, Route, Navigate, Link } from 'react-router-dom';
import { LoginPage } from '../features/auth/LoginPage';
import { DashboardPage } from '../features/dashboard/DashboardPage';
import { DocumentsPage } from '../features/documents/DocumentsPage';

function Shell() {
  return <div><nav className="p-4 bg-slate-900 flex gap-4"><Link to="/dashboard">Dashboard</Link><Link to="/documents">Documents</Link></nav><Routes><Route path="/dashboard" element={<DashboardPage />} /><Route path="/documents" element={<DocumentsPage />} /><Route path="*" element={<Navigate to="/dashboard" />} /></Routes></div>;
}

export function AppRouter() {
  return <Routes><Route path="/login" element={<LoginPage />} /><Route path="/*" element={<Shell />} /></Routes>;
}
