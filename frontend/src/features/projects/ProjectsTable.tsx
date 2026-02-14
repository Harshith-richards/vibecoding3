import { useMemo } from 'react';
import { useReactTable, getCoreRowModel, ColumnDef, flexRender } from '@tanstack/react-table';

type Project = { code: string; name: string; status: string; budgetAmount: number; currency: string };

export function ProjectsTable() {
  const data = useMemo<Project[]>(() => [{ code: 'AIR-MEGA-01', name: 'Global Airport Expansion', status: 'Active', budgetAmount: 125000000, currency: 'USD' }], []);
  const columns = useMemo<ColumnDef<Project>[]>(() => [
    { accessorKey: 'code', header: 'Code' },
    { accessorKey: 'name', header: 'Name' },
    { accessorKey: 'status', header: 'Status' },
    { accessorKey: 'budgetAmount', header: 'Budget' },
    { accessorKey: 'currency', header: 'Currency' }
  ], []);

  const table = useReactTable({ data, columns, getCoreRowModel: getCoreRowModel() });

  return <table className="w-full text-sm"><thead>{table.getHeaderGroups().map(hg => <tr key={hg.id}>{hg.headers.map(h => <th key={h.id}>{flexRender(h.column.columnDef.header, h.getContext())}</th>)}</tr>)}</thead><tbody>{table.getRowModel().rows.map(r => <tr key={r.id}>{r.getVisibleCells().map(c => <td key={c.id}>{flexRender(c.column.columnDef.cell, c.getContext())}</td>)}</tr>)}</tbody></table>;
}
