           CREATE UNIQUE INDEX "UX_Sachs_TenSach"
ON "Sachs" (LOWER(TRIM("TenSach")));

INSERT INTO "Sachs" ("TenSach", "TacGia", "Gia", "SoLuong")
VALUES
    ('Dế mèn phiêu lưu ký', 'Tô Hoài', 95000, 10),
    ('Doraemon', 'Fujiko F. Fujio', 50000, 30),
    ('Đại Việt sử ký', 'Lê Văn Hưu', 500000, 0);

DELETE FROM "Sachs"
WHERE "MaSach" IN (1, 9, 10);



CREATE UNIQUE INDEX "UX_TheLoais_TenTheLoai"
ON "TheLoais" (LOWER(TRIM("TenTheLoai")));

INSERT INTO "TheLoais" ("TenTheLoai", "MoTa")
VALUES
    ('Công nghệ', 'Sách về công nghệ thông tin, lập trình và máy tính'),
    ('Văn học', 'Sách văn học Việt Nam và nước ngoài'),
    ('Lịch sử', 'Sách về lịch sử Việt Nam và thế giới'),
    ('Khoa học', 'Sách về khoa học tự nhiên và khám phá');

INSERT INTO "TheLoais" ("TenTheLoai", "MoTa")
VALUES
    ('Giải trí', 'Sách/tạp trí/truyện tranh về nghệ thuật, âm nhạc và các sở thích cá nhân');

SELECT "MaSach", "TenSach", "MaTheLoai"
FROM "Sachs"
ORDER BY "MaSach";

UPDATE "Sachs" SET "MaTheLoai" = 3 WHERE "MaSach" = 3;
UPDATE "Sachs" SET "MaTheLoai" = 5 WHERE "MaSach" IN (4,6);
UPDATE "Sachs" SET "MaTheLoai" = 2 WHERE "MaSach" = 8;

SELECT 
    u."UserName",
    u."Email",
    r."Name" AS "RoleName"
FROM "AspNetUsers" u
JOIN "AspNetUserRoles" ur ON u."Id" = ur."UserId"
JOIN "AspNetRoles" r ON ur."RoleId" = r."Id"
WHERE u."UserName" = 'AdminBookStore';

SELECT
    "MaGiaoDich",
    "MaGiaoDichCode",
    "MaVi",
    "LoaiGiaoDich",
    "SoTien"
FROM "GiaoDichVis";

UPDATE "DonHangs"
SET "MaXacNhan" = REPLACE(gen_random_uuid()::text, '-', '')
WHERE "MaXacNhan" = '';

SELECT
    "MaGiaoDichCode",
    "MaVi",
    "LoaiGiaoDich",
    "SoTien",
    "MaDonHang"
FROM "GiaoDichVis"
ORDER BY "MaGiaoDich" DESC
LIMIT 5;
	
SELECT*FROM "Sachs";
SELECT*fROM "TheLoais";
SELECT*FROM "AspNetRoles";
SELECT*FROM "AspNetUsers";
SELECT*FROM "ViTiens";
SELECT*FROM "DonHangs";
SELECT*FROM "GiaoDichVis";
