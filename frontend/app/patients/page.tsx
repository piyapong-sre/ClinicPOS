'use client';

import { useState, useEffect, useCallback } from 'react';
import { Patient, PagedResult } from '@/lib/types';
import { patientApi, ApiError } from '@/lib/api';
import { useAuth } from '@/lib/auth';
import PatientTable from '@/components/PatientTable';
import BranchFilter from '@/components/BranchFilter';
import Pagination from '@/components/Pagination';
import CreatePatientForm from '@/components/CreatePatientForm';
import AuthGuard from '@/components/AuthGuard';
import Navbar from '@/components/Navbar';

function PatientsPageContent() {
  const { hasPermission } = useAuth();
  const [patients, setPatients] = useState<Patient[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [showCreateForm, setShowCreateForm] = useState(false);
  
  // Pagination state
  const [currentPage, setCurrentPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const [totalCount, setTotalCount] = useState(0);
  const pageSize = 10;
  
  // Filter state
  const [selectedBranchId, setSelectedBranchId] = useState('');

  // Permission check
  const canCreate = hasPermission('PatientsCreate');

  const fetchPatients = useCallback(async () => {
    setIsLoading(true);
    setError(null);
    
    try {
      const result: PagedResult<Patient> = await patientApi.getAll(
        currentPage,
        pageSize,
        selectedBranchId || undefined
      );
      
      setPatients(result.items);
      setTotalPages(result.totalPages);
      setTotalCount(result.totalCount);
    } catch (err) {
      if (err instanceof ApiError) {
        setError(err.message);
      } else {
        setError('ไม่สามารถโหลดข้อมูลผู้ป่วยได้ กรุณาลองใหม่อีกครั้ง');
      }
      setPatients([]);
    } finally {
      setIsLoading(false);
    }
  }, [currentPage, pageSize, selectedBranchId]);

  useEffect(() => {
    fetchPatients();
  }, [fetchPatients]);

  const handleBranchChange = (branchId: string) => {
    setSelectedBranchId(branchId);
    setCurrentPage(1); // Reset to first page when filter changes
  };

  const handlePageChange = (page: number) => {
    setCurrentPage(page);
  };

  const handleCreateSuccess = () => {
    setShowCreateForm(false);
    setCurrentPage(1);
    fetchPatients();
  };

  return (
    <>
      <Navbar />
      <div className="min-h-screen bg-zinc-100 dark:bg-zinc-950">
        {/* Header */}
        <header className="bg-white dark:bg-zinc-900 shadow">
          <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-4">
            <div className="flex justify-between items-center">
              <div>
                <h1 className="text-2xl font-bold text-zinc-900 dark:text-white">
                  ระบบจัดการผู้ป่วย
                </h1>
                <p className="text-sm text-zinc-500 dark:text-zinc-400 mt-1">
                  ClinicPOS - Patient Management
                </p>
              </div>
            </div>
          </div>
        </header>

        {/* Main Content */}
        <main className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
          {/* Actions Bar */}
          <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4 mb-6">
            <BranchFilter
              selectedBranchId={selectedBranchId}
              onBranchChange={handleBranchChange}
            />
            
            {canCreate && (
              <button
                onClick={() => setShowCreateForm(true)}
                className="inline-flex items-center px-4 py-2 border border-transparent text-sm font-medium rounded-md shadow-sm text-white bg-blue-600 hover:bg-blue-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500 transition-colors"
              >
                <svg
                  className="h-5 w-5 mr-2"
                  xmlns="http://www.w3.org/2000/svg"
                  viewBox="0 0 20 20"
                  fill="currentColor"
                >
                  <path
                    fillRule="evenodd"
                    d="M10 3a1 1 0 011 1v5h5a1 1 0 110 2h-5v5a1 1 0 11-2 0v-5H4a1 1 0 110-2h5V4a1 1 0 011-1z"
                    clipRule="evenodd"
                  />
                </svg>
                เพิ่มผู้ป่วยใหม่
              </button>
            )}
          </div>

          {/* Error Message */}
        {error && (
          <div className="mb-6 p-4 bg-red-50 dark:bg-red-900/20 border border-red-200 dark:border-red-800 rounded-lg">
            <div className="flex">
              <div className="shrink-0">
                <svg className="h-5 w-5 text-red-400" viewBox="0 0 20 20" fill="currentColor">
                  <path fillRule="evenodd" d="M10 18a8 8 0 100-16 8 8 0 000 16zM8.707 7.293a1 1 0 00-1.414 1.414L8.586 10l-1.293 1.293a1 1 0 101.414 1.414L10 11.414l1.293 1.293a1 1 0 001.414-1.414L11.414 10l1.293-1.293a1 1 0 00-1.414-1.414L10 8.586 8.707 7.293z" clipRule="evenodd" />
                </svg>
              </div>
              <div className="ml-3">
                <p className="text-sm text-red-800 dark:text-red-300">{error}</p>
              </div>
              <div className="ml-auto pl-3">
                <button
                  onClick={fetchPatients}
                  className="text-sm text-red-600 dark:text-red-400 hover:text-red-500 font-medium"
                >
                  ลองใหม่
                </button>
              </div>
            </div>
          </div>
        )}

        {/* Patient Table */}
        <PatientTable patients={patients} isLoading={isLoading} />

        {/* Pagination */}
        {!isLoading && patients.length > 0 && totalPages > 0 && (
          <Pagination
            currentPage={currentPage}
            totalPages={totalPages}
            onPageChange={handlePageChange}
            totalCount={totalCount}
            pageSize={pageSize}
          />
        )}
      </main>

      {/* Create Patient Modal */}
      {showCreateForm && canCreate && (
        <div className="fixed inset-0 z-50 overflow-y-auto">
          <div className="flex items-center justify-center min-h-screen px-4 pt-4 pb-20 text-center sm:p-0">
            {/* Backdrop */}
            <div
              className="fixed inset-0 bg-zinc-500 bg-opacity-75 dark:bg-zinc-900 dark:bg-opacity-75 transition-opacity"
              onClick={() => setShowCreateForm(false)}
            ></div>

            {/* Modal */}
            <div className="relative z-10">
              <CreatePatientForm
                onSuccess={handleCreateSuccess}
                onCancel={() => setShowCreateForm(false)}
              />
            </div>
          </div>
        </div>
      )}
    </div>
    </>
  );
}

export default function PatientsPage() {
  return (
    <AuthGuard>
      <PatientsPageContent />
    </AuthGuard>
  );
}
