// Import-related interfaces mirroring backend DTOs

export interface ImportResult {
  totalProcessed: number;
  successCount: number;
  errorCount: number;
  errors: string[];
}
