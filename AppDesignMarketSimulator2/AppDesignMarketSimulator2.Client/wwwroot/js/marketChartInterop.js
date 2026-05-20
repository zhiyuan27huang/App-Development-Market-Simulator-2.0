// Simple interop that doesn't rely on remote script injection. Assumes apexcharts is already loaded on the page.
window.marketChartInterop = (function(){
 const charts = {};
 function init(chartId, opts){
 const title = (opts && opts.title) ? opts.title : '';
 const maxPoints = (opts && opts.maxPoints) ? opts.maxPoints :200;
 const series = [{ name: title || 'Price', data: [] }];
 const options = {
 chart: { id: chartId, type: 'line', animations: { enabled: true }, toolbar: { show: true }, zoom: { enabled: true } },
 series: series,
 xaxis: { type: 'numeric', title: { text: 'Ticks' }, min:0, max: maxPoints },
 yaxis: { title: { text: 'Price' } },
 title: { text: title, align: 'left' },
 responsive: [{ breakpoint:768, options: { chart: { height:260 } } }]
 };
 const el = document.getElementById(chartId);
 if (!el) return;
 const chart = new ApexCharts(el, options);
 chart.render();
 charts[chartId] = { chart: chart, maxPoints: maxPoints, series: series[0].data };
 }
 function addPoint(chartId, x, y){
 const entry = charts[chartId];
 if (!entry) return;
 const chart = entry.chart;
 const maxPoints = entry.maxPoints;
 const data = entry.series;
 data.push([x, y]);
 if (data.length > maxPoints){
 data.shift();
 }
 const windowWidth = Math.min(maxPoints, data.length);
 const minX = data.length >0 ? data[0][0] :0;
 const maxX = data.length >0 ? data[data.length -1][0] : windowWidth;
 try{
 chart.updateSeries([{ data: data }], true);
 chart.updateOptions({ xaxis: { min: minX, max: maxX } }, false, true);
 }catch(e){
 console.error(e);
 }
 }
 function clear(chartId){
 const entry = charts[chartId];
 if (!entry) return;
 const chart = entry.chart;
 entry.series.length =0;
 try{
 chart.updateSeries([{ data: [] }], true);
 chart.updateOptions({ xaxis: { min:0, max: entry.maxPoints } }, false, true);
 chart.clearAnnotations();
 }catch(e){
 console.error(e);
 }
 }
 return { init, addPoint, clear };
})();
