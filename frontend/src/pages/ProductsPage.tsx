import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { Row, Col, Typography, Space, Select, Spin, Empty } from 'antd';
import { apiClient } from '../api/client';
import { ProductCard } from '../components/ProductCard';
import { ProductSizeOptions } from '../types/enums';

const { Title } = Typography;

export const ProductsPage = () => {
  const [selectedTypeId, setSelectedTypeId] = useState<number | undefined>();
  const [selectedSize, setSelectedSize] = useState<string | undefined>();

  const { data: products, isLoading: productsLoading } = useQuery({
    queryKey: ['products'],
    queryFn: () => apiClient.getProducts(),
  });

  const { data: productTypes, isLoading: typesLoading } = useQuery({
    queryKey: ['productTypes'],
    queryFn: () => apiClient.getProductTypes(),
  });

  const filteredProducts = products?.filter((p) => {
    if (selectedTypeId && p.productTypeId !== selectedTypeId) return false;
    if (selectedSize && p.size !== selectedSize) return false;
    return true;
  });

  if (productsLoading || typesLoading) {
    return (
      <div style={{ textAlign: 'center', padding: '50px' }}>
        <Spin size="large" />
      </div>
    );
  }

  return (
    <div>
      <Title level={2}>Товары</Title>
      <Space style={{ marginBottom: 24 }}>
        <Select
          placeholder="Выберите категорию"
          style={{ width: 200 }}
          allowClear
          value={selectedTypeId}
          onChange={setSelectedTypeId}
          options={productTypes?.map((type) => ({
            label: type.name,
            value: type.id,
          }))}
        />
        <Select
          placeholder="Выберите размер"
          style={{ width: 200 }}
          allowClear
          value={selectedSize}
          onChange={setSelectedSize}
          options={ProductSizeOptions}
        />
      </Space>
      {filteredProducts && filteredProducts.length > 0 ? (
        <Row gutter={[16, 16]}>
          {filteredProducts.map((product) => (
            <Col xs={24} sm={12} md={8} lg={6} key={product.id}>
              <ProductCard product={product} />
            </Col>
          ))}
        </Row>
      ) : (
        <Empty description="Товары не найдены" />
      )}
    </div>
  );
};
