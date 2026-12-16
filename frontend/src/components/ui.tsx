import React from 'react';

export function Button(props: React.ButtonHTMLAttributes<HTMLButtonElement>) {
  return <button {...props} />;
}

export function TextInput(props: React.InputHTMLAttributes<HTMLInputElement>) {
  return <input {...props} />;
}

export function SelectInput(props: React.SelectHTMLAttributes<HTMLSelectElement>) {
  return <select {...props} />;
}

export function BrandIcon({ alt = 'RalseiFlow', className = '' }: { alt?: string; className?: string }) {
  return <img src="/logo.svg" alt={alt} className={`brand-icon ${className}`} />;
}

export function Field({ label, children }: { label: string; children: React.ReactNode }) {
  return <label><span>{label}</span>{children}</label>;
}

export function StatusBadge({ status, children }: { status: number; children: React.ReactNode }) {
  return <span className={`status-badge s${status}`}>{children}</span>;
}

export function Pill({ tone = 'default', children }: { tone?: 'default' | 'muted'; children: React.ReactNode }) {
  return <span className={tone === 'muted' ? 'pill muted' : 'pill'}>{children}</span>;
}

export function Notice({ kind, children, onDismiss }: { kind: 'error' | 'success' | 'warning'; children: React.ReactNode; onDismiss?: () => void }) {
  return <div className={`toast ${kind}`}>{children}{onDismiss && <Button aria-label="Dismiss" onClick={onDismiss}>×</Button>}</div>;
}
