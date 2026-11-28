import { z } from 'zod';
import { utf8ByteLength } from '@/utils/format';

export const loginSchema = z.object({
  email: z.string().trim().min(1, 'E-poçt ünvanı tələb olunur.').email('Düzgün e-poçt ünvanı daxil edin.'),
  password: z.string().min(1, 'Şifrə tələb olunur.'),
});

export const registerSchema = z
  .object({
    fullName: z
      .string()
      .trim()
      .min(1, 'Ad və soyad tələb olunur.')
      .max(100, 'Ad və soyad 100 simvoldan uzun ola bilməz.'),
    email: z
      .string()
      .trim()
      .min(1, 'E-poçt ünvanı tələb olunur.')
      .email('Düzgün e-poçt ünvanı daxil edin.')
      .max(256, 'E-poçt 256 simvoldan uzun ola bilməz.'),
    password: z
      .string()
      .min(8, 'Şifrə ən azı 8 simvol olmalıdır.')
      .refine((v) => utf8ByteLength(v) <= 72, 'Şifrə 72 UTF-8 baytdan uzun ola bilməz.'),
    confirmPassword: z.string().min(1, 'Şifrə təkrarı tələb olunur.'),
  })
  .refine((data) => data.password === data.confirmPassword, {
    path: ['confirmPassword'],
    message: 'Şifrə və təkrarı üst-üstə düşmür.',
  });

export const checkoutSchema = z
  .object({
    orderType: z.enum(['DineIn', 'Takeaway', 'Delivery']),
    deliveryAddress: z.string().max(500, 'Ünvan 500 simvoldan uzun ola bilməz.').optional(),
  })
  .superRefine((data, ctx) => {
    if (data.orderType === 'Delivery' && (!data.deliveryAddress || data.deliveryAddress.trim().length === 0)) {
      ctx.addIssue({
        code: 'custom',
        path: ['deliveryAddress'],
        message: 'Çatdırılma sifarişi üçün ünvan daxil edilməlidir.',
      });
    }
  });

export const categorySchema = z.object({
  name: z.string().trim().min(1, 'Kateqoriya adı tələb olunur.').max(100, 'Maksimum 100 simvol.'),
  description: z.string().trim().max(500, 'Maksimum 500 simvol.').optional().or(z.literal('')),
});

export const ingredientSchema = z.object({
  name: z.string().trim().min(1, 'İnqrediyent adı tələb olunur.').max(100, 'Maksimum 100 simvol.'),
  description: z.string().trim().max(500, 'Maksimum 500 simvol.').optional().or(z.literal('')),
});

export const productSchema = z.object({
  name: z.string().trim().min(1, 'Məhsul adı tələb olunur.').max(150, 'Maksimum 150 simvol.'),
  description: z.string().trim().max(1000, 'Maksimum 1000 simvol.').optional().or(z.literal('')),
  basePrice: z.coerce
    .number()
    .min(0, 'Qiymət mənfi ola bilməz.')
    .refine((n) => Math.round(n * 100) === n * 100, 'Qiymət maksimum 2 onluq rəqəm ola bilər.'),
  categoryId: z.string().uuid('Düzgün kateqoriya seçin.'),
});

export type LoginFormValues = z.infer<typeof loginSchema>;
export type RegisterFormValues = z.infer<typeof registerSchema>;
export type CheckoutFormValues = z.infer<typeof checkoutSchema>;
export type CategoryFormValues = z.infer<typeof categorySchema>;
export type IngredientFormValues = z.infer<typeof ingredientSchema>;
export type ProductFormValues = z.infer<typeof productSchema>;
