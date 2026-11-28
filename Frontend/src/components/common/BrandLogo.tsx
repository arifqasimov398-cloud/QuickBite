import { Flame } from 'lucide-react';

interface BrandLogoProps {
  inverted?: boolean;
  size?: 'sm' | 'md' | 'lg';
}

export function BrandLogo({ inverted = false, size = 'md' }: BrandLogoProps) {
  const textSize = size === 'lg' ? 'text-2xl' : size === 'sm' ? 'text-lg' : 'text-xl';
  const iconBox = size === 'lg' ? 'h-10 w-10' : size === 'sm' ? 'h-8 w-8' : 'h-9 w-9';

  return (
    <span className="inline-flex items-center gap-2.5 select-none">
      <span
        className={`${iconBox} inline-flex items-center justify-center rounded-xl bg-[#FF5C00] text-white shadow-sm`}
      >
        <Flame className="h-5 w-5 fill-[#FFC83D] text-[#FFC83D]" aria-hidden="true" />
      </span>
      <span
        className={`${textSize} font-extrabold tracking-tight font-['Outfit',sans-serif] ${
          inverted ? 'text-white' : 'text-[#191919]'
        }`}
      >
        Quick<span className="text-[#FF5C00]">Bite</span>
      </span>
    </span>
  );
}
