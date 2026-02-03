import { useState } from 'react';
import { Layout, Button, Space, Typography, Drawer, Menu } from 'antd';
import { 
  MoonOutlined, 
  SunOutlined, 
  ShoppingCartOutlined, 
  MenuOutlined,
  ShoppingOutlined,
  SettingOutlined,
  AppstoreOutlined,
} from '@ant-design/icons';
import { Outlet, Link, useNavigate, useLocation } from 'react-router-dom';

const { Header, Content } = Layout;
const { Title } = Typography;

interface AppLayoutProps {
  isDark: boolean;
  toggleTheme: () => void;
}

export const AppLayout = ({ isDark, toggleTheme }: AppLayoutProps) => {
  const navigate = useNavigate();
  const location = useLocation();
  const [drawerOpen, setDrawerOpen] = useState(false);

  const menuItems = [
    {
      key: '/',
      icon: <ShoppingOutlined />,
      label: 'Товары',
    },
    {
      key: '/cart',
      icon: <ShoppingCartOutlined />,
      label: 'Корзина',
    },
    {
      type: 'divider' as const,
    },
    {
      key: '/products/manage',
      icon: <SettingOutlined />,
      label: 'Управление товарами',
    },
    {
      key: '/product-types/manage',
      icon: <AppstoreOutlined />,
      label: 'Управление типами',
    },
  ];

  const handleMenuClick = ({ key }: { key: string }) => {
    navigate(key);
    setDrawerOpen(false);
  };

  const sidebarContent = (
    <Menu
      mode="inline"
      selectedKeys={[location.pathname]}
      items={menuItems}
      onClick={handleMenuClick}
      style={{ height: '100%', borderRight: 0 }}
    />
  );

  return (
    <Layout style={{ minHeight: '100vh' }}>
      <Header 
        style={{ 
          display: 'flex', 
          justifyContent: 'space-between', 
          alignItems: 'center',
          padding: '0 16px',
          position: 'sticky',
          top: 0,
          zIndex: 1000
        }}
      >
        <Space>
            <Button
              type="text"
              icon={<MenuOutlined />}
              onClick={() => setDrawerOpen(true)}
              style={{ color: 'white' }}
            />
          <Link to="/" style={{ color: 'inherit', textDecoration: 'none' }}>
            <Title level={3} style={{ margin: 0, color: 'white' }}>
              Магазин
            </Title>
          </Link>
        </Space>
        <Space>
          <Button
            type="text"
            icon={isDark ? <SunOutlined /> : <MoonOutlined />}
            onClick={toggleTheme}
            style={{ color: 'white' }}
          >
            {isDark ? 'Светлая' : 'Темная'}
          </Button>
        </Space>
      </Header>

      <Layout>

        <Drawer
          title="Меню"
          placement="left"
          onClose={() => setDrawerOpen(false)}
          open={drawerOpen}
          size={280}
          styles={{ body: { padding: 0 } }}
        >
          {sidebarContent}
        </Drawer>

        <Content style={{ padding: '16px', minHeight: 'calc(100vh - 64px)' }}>
          <Outlet />
        </Content>
      </Layout>
    </Layout>
  );
};
