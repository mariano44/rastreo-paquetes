import { Link, useParams } from 'react-router'
import { api, type EnvioDetalle, type Sucursal } from '../api'
import { Aviso, Campo, EstadoEtiqueta, fechaCorta, fechaHora, Formulario, NOMBRE_ESTADO, useCarga } from '../comunes'

export function EnvioDetallePagina() {
  const { id } = useParams()
  const { datos: envio, error, setDatos } = useCarga<EnvioDetalle>(`envios/${id}`)
  const sucursales = useCarga<Sucursal[]>('sucursales')
  if (error) return <Aviso>{error}</Aviso>
  if (!envio) return <p className="tenue">Cargando…</p>

  return (
    <>
      <p><Link to="/envios">← Envíos</Link></p>
      <div className="encabezado">
        <h1 className="guia">{envio.numeroGuia}</h1>
        <EstadoEtiqueta estado={envio.estado} />
      </div>
      <div className="detalle">
        <div>
          <section className="tarjeta">
            <h2>Datos del envío</h2>
            <dl className="ficha">
              <dt>Cliente</dt><dd>{envio.cliente}</dd>
              <dt>Destinatario</dt><dd>{envio.destinatarioNombre}, {envio.destinatarioTelefono}</dd>
              <dt>Dirección</dt><dd>{envio.direccionEntrega}</dd>
              <dt>Ruta</dt><dd>{envio.origen} → {envio.destino}</dd>
              <dt>Peso</dt><dd>{envio.pesoKg} kg</dd>
              <dt>Registrado</dt><dd>{fechaHora(envio.fechaRegistro)}</dd>
              <dt>Entrega estimada</dt><dd>{fechaCorta(envio.fechaEntregaEstimada)}</dd>
              {envio.fechaEntrega && <><dt>Entregado</dt><dd>{fechaHora(envio.fechaEntrega)}</dd></>}
            </dl>
            <Link to={`/rastreo/${envio.numeroGuia}`}>Ver lo que ve el cliente</Link>
          </section>
          <section className="tarjeta">
            <h2>Historial</h2>
            <ol className="historial">
              {envio.eventos.map((e, i) => (
                <li key={i} className={`punto-${e.estado}`}>
                  <strong>{NOMBRE_ESTADO[e.estado]}</strong>
                  <span className="tenue">{fechaHora(e.fecha)}, {e.sucursal}, por {e.usuario}</span>
                  {e.nota && <span>{e.nota}</span>}
                </li>
              ))}
            </ol>
          </section>
        </div>
        <section className="tarjeta">
          <h2>Cambiar estado</h2>
          <Aviso>{sucursales.error}</Aviso>
          {envio.estadosSiguientes.length === 0 ? <p className="tenue">El envío ya se entregó y no admite más cambios.</p> : (
            <Formulario key={envio.eventos.length} boton="Guardar cambio" alEnviar={async (c) => {
              setDatos(await api<EnvioDetalle>(`envios/${id}/estado`, { ...c, sucursalId: Number(c.sucursalId) }))
            }}>
              <Campo etiqueta="Nuevo estado">
                <select name="estado">
                  {envio.estadosSiguientes.map((e) => <option key={e} value={e}>{NOMBRE_ESTADO[e]}</option>)}
                </select>
              </Campo>
              <Campo etiqueta="Sucursal">
                <select name="sucursalId" required defaultValue="">
                  <option value="" disabled>Elige una sucursal</option>
                  {sucursales.datos?.map((s) => <option key={s.id} value={s.id}>{s.nombre}</option>)}
                </select>
              </Campo>
              <Campo etiqueta="Nota interna (obligatoria si hay incidencia)"><textarea name="nota" rows={3} maxLength={500} /></Campo>
            </Formulario>
          )}
        </section>
      </div>
    </>
  )
}
