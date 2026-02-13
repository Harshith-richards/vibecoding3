import { useState } from 'react';
import { useDispatch } from 'react-redux';
import { setAuth } from './authSlice';

export function LoginPage() {
  const dispatch = useDispatch();
  const [email, setEmail] = useState('admin@platform.local');
  const [password, setPassword] = useState('P@ssw0rd!');

  const login = () => {
    dispatch(setAuth({ token: 'demo-token', tenantId: 'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa' }));
    console.log(email, password);
  };

  return (
    <div className="min-h-screen flex items-center justify-center">
      <div className="w-full max-w-md bg-slate-900 p-8 rounded-lg border border-slate-800">
        <h1 className="text-2xl font-bold mb-4">Enterprise Login</h1>
        <input className="w-full mb-3 p-2 bg-slate-800" value={email} onChange={(e) => setEmail(e.target.value)} />
        <input className="w-full mb-3 p-2 bg-slate-800" type="password" value={password} onChange={(e) => setPassword(e.target.value)} />
        <button onClick={login} className="w-full bg-blue-600 p-2 rounded">Sign In</button>
      </div>
    </div>
  );
}
