'use client';

interface BranchFilterProps {
  selectedBranchId: string;
  onBranchChange: (branchId: string) => void;
}

// Demo branches - in production this would come from API
const DEMO_BRANCHES = [
  { id: '00000000-0000-0000-0000-000000000001', name: 'สาขาสยาม' },
  { id: '00000000-0000-0000-0000-000000000002', name: 'สาขาลาดพร้าว' },
  { id: '00000000-0000-0000-0000-000000000003', name: 'สาขาบางนา' },
];

export default function BranchFilter({ selectedBranchId, onBranchChange }: BranchFilterProps) {
  return (
    <div className="flex items-center gap-2">
      <label htmlFor="branchFilter" className="text-sm font-medium text-zinc-700 dark:text-zinc-300">
        กรองตามสาขา:
      </label>
      <select
        id="branchFilter"
        value={selectedBranchId}
        onChange={(e) => onBranchChange(e.target.value)}
        className="px-3 py-2 border border-zinc-300 dark:border-zinc-700 rounded-md shadow-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-zinc-800 dark:text-white text-sm"
      >
        <option value="">ทุกสาขา</option>
        {DEMO_BRANCHES.map(branch => (
          <option key={branch.id} value={branch.id}>
            {branch.name}
          </option>
        ))}
      </select>
    </div>
  );
}
